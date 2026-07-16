<?php
require_once 'conexion.php';

$dui = $nombres = $apellidos = $fecha_nacimiento = $sexo = $telefono = $correo = $institucion_estudio = $promedio_raw = $ingreso_familiar_raw = $id_tipo = "";
$errores = [];

try {
    $stmt_becas = $pdo->query("SELECT id_tipo, nombre, monto_mensual, cupo_anual FROM tipos_beca WHERE activo = 1");
    $tipos_beca = $stmt_becas->fetchAll();
} catch (\PDOException $e) {
    die("Error de servidor al cargar las becas: " . $e->getMessage());
}

// validar edad
$fecha_maxima_nac = date('Y-m-d', strtotime('-15 years')); 
$fecha_minima_nac = date('Y-m-d', strtotime('-30 years')); 

/* validar el algoritmo oficial del DUI en El Salvador */
function validarDuiSalvador($dui) {
    if (!preg_match('/^\d{8}-\d$/', $dui)) { return false; }
    
    $partes = explode('-', $dui);
    $digitos = $partes[0];
    $verificador = intval($partes[1]);
    
    $suma = 0;
    for ($i = 0; $i < 8; $i++) {
        $suma += intval($digitos[$i]) * (9 - $i);
    }
    
    $residuo = $suma % 10;
    $digito_calculado = (10 - $residuo) % 10;
    
    return ($verificador === $digito_calculado);
}

if ($_SERVER["REQUEST_METHOD"] == "POST") {
    
    $dui                 = isset($_POST['dui']) ? trim($_POST['dui']) : '';
    $nombres             = isset($_POST['nombres']) ? trim($_POST['nombres']) : '';
    $apellidos           = isset($_POST['apellidos']) ? trim($_POST['apellidos']) : '';
    $fecha_nacimiento    = isset($_POST['fecha_nacimiento']) ? $_POST['fecha_nacimiento'] : '';
    $sexo                = isset($_POST['sexo']) ? $_POST['sexo'] : '';
    $telefono            = isset($_POST['telefono']) ? trim($_POST['telefono']) : '';
    $correo              = isset($_POST['correo']) ? trim($_POST['correo']) : '';
    $institucion_estudio = isset($_POST['institucion_estudio']) ? trim($_POST['institucion_estudio']) : '';
    $promedio_raw        = isset($_POST['promedio']) ? $_POST['promedio'] : '';
    $ingreso_familiar_raw = isset($_POST['ingreso_familiar']) ? $_POST['ingreso_familiar'] : '';
    $id_tipo             = isset($_POST['id_tipo']) ? intval($_POST['id_tipo']) : '';



    // Validar DUI
    if (empty($dui)) {
        $errores['dui'] = "El DUI es requerido.";
    } elseif (!validarDuiSalvador($dui)) {
        $errores['dui'] = "DUI no válido o no cumple con el algoritmo oficial.";
    }

    // Validar Nombres
    if (empty($nombres)) {
        $errores['nombres'] = "Los nombres son requeridos.";
    }

    // Validar Apellidos
    if (empty($apellidos)) {
        $errores['apellidos'] = "Los apellidos son requeridos.";
    }

    // Validar Edad 
    if (empty($fecha_nacimiento)) {
        $errores['fecha_nacimiento'] = "La fecha de nacimiento es requerida.";
    } else {
        $nacimiento = new DateTime($fecha_nacimiento);
        $hoy = new DateTime();
        $edad = $hoy->diff($nacimiento)->y; // Obtiene el intervalo en años
        if ($edad < 15 || $edad > 30) {
            $errores['fecha_nacimiento'] = "Debes tener entre 15 y 30 años (Edad actual: $edad años).";
        }
    }

    // Validar Sexo
    if (empty($sexo)) {
        $errores['sexo'] = "El género es requerido.";
    }

    // Validar Teléfono
    if (empty($telefono)) {
        $errores['telefono'] = "El teléfono es requerido.";
    } elseif (!preg_match('/^[67]\d{3}-\d{4}$/', $telefono)) { // Debe iniciar con 6 o 7
        $errores['telefono'] = "Debe iniciar con 6 o 7 en formato ####-####.";
    }

    // Validar Correo 
    $correo_filtrado = null;
    if (!empty($correo)) {
        if (!filter_var($correo, FILTER_VALIDATE_EMAIL)) {
            $errores['correo'] = "El formato de correo no es correcto.";
        } else {
            $correo_filtrado = $correo;
        }
    }

    // Validar Institución
    if (empty($institucion_estudio)) {
        $errores['institucion_estudio'] = "La institución de estudio es requerida.";
    }

    // Validar Promedio Escolar
    $promedio = filter_var($promedio_raw, FILTER_VALIDATE_FLOAT);
    if ($promedio_raw === '') {
        $errores['promedio'] = "El promedio es requerido.";
    } elseif ($promedio === false || $promedio < 6.00 || $promedio > 10.00) { // Límites establecidos
        $errores['promedio'] = "Debe ser un número comprendido entre 6.00 y 10.00.";
    }

    // Validar Ingreso Familiar
    $ingreso_familiar = filter_var($ingreso_familiar_raw, FILTER_VALIDATE_FLOAT);
    if ($ingreso_familiar_raw === '') {
        $errores['ingreso_familiar'] = "El ingreso familiar es requerido.";
    } elseif ($ingreso_familiar === false || $ingreso_familiar < 0 || $ingreso_familiar > 9999.99) {
        $errores['ingreso_familiar'] = "Monto inválido (Límite máximo: $9,999.99).";
    }

    // Validar Relación Foránea (Tipo de Beca)
    if (empty($id_tipo)) {
        $errores['id_tipo'] = "Debes seleccionar un tipo de beca.";
    } else {
        // Consulta preparada para comprobar que el ID enviado realmente exista en tipos_beca y esté activo
        $stmt_fk = $pdo->prepare("SELECT id_tipo FROM tipos_beca WHERE id_tipo = ? AND activo = 1");
        $stmt_fk->execute([$id_tipo]);
        if (!$stmt_fk->fetch()) {
            $errores['id_tipo'] = "La beca elegida no es válida o está inactiva.";
        }
    }

    // guardar en la base si no hay errores
    if (empty($errores)) {
        try {
            $sql = "INSERT INTO aspirantes (dui, nombres, apellidos, fecha_nacimiento, sexo, telefono, correo, institucion_estudio, promedio, ingreso_familiar, id_tipo) 
                    VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";
            $stmt = $pdo->prepare($sql);
            
            $stmt->execute([
                $dui, $nombres, $apellidos, $fecha_nacimiento, $sexo, 
                $telefono, $correo_filtrado, $institucion_estudio, $promedio, 
                $ingreso_familiar, $id_tipo
            ]);

            // Obtenemos el ID autoincremental recién generado por MySQL
            $id_nuevo = $pdo->lastInsertId();
            

            header("Location: gracias.php?id=" . $id_nuevo);
            exit;

        } catch (\PDOException $e) {
            if ($e->getCode() == '23000') {
                $errores['dui'] = "Ya existe una inscripción con ese DUI.";
            } else {
                $errores['global'] = "Error interno en la base de datos: " . $e->getMessage();
            }
        }
    }
}
?>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Beca Joven Lourdes 2026</title>
    <link rel="stylesheet" href="estilos.css">
</head>
<body>

<div class="container">
    
    <div class="header">
        <h1>Beca Joven Lourdes 2026</h1>
        <p>Completa tus datos para inscribirte. Todos los campos marcados con * son obligatorios.</p>
    </div>

    <div class="form-body">
        
        <?php if (isset($errores['global'])): ?>
            <div class="alert alert-error"><?php echo $errores['global']; ?></div>
        <?php endif; ?>

        <form action="inscripcion.php" method="POST" autocomplete="off">
            
            <div class="section-title">● Datos Personales</div>
            
            <div class="row">
                <div class="col">
                    <label for="dui">DUI <span>*</span></label>
                    <input type="text" id="dui" name="dui" placeholder="00000000-0" required maxlength="10" 
                           pattern="\d{8}-\d" title="Formato requerido: 00000000-0"
                           value="<?php echo htmlspecialchars($dui); ?>">
                    
                    <?php if (isset($errores['dui'])): ?>
                        <span class="error-message">⚠️ <?php echo $errores['dui']; ?></span>
                    <?php else: ?>
                        <span class="help-text">Formato obligatorio: 00000000-0</span>
                    <?php endif; ?>
                </div>
            </div>

            <div class="row">
                <div class="col">
                    <label for="nombres">Nombres <span>*</span></label>
                    <input type="text" id="nombres" name="nombres" required maxlength="60" 
                           value="<?php echo htmlspecialchars($nombres); ?>">
                    <?php if (isset($errores['nombres'])): ?>
                        <span class="error-message">⚠️ <?php echo $errores['nombres']; ?></span>
                    <?php endif; ?>
                </div>
                <div class="col">
                    <label for="apellidos">Apellidos <span>*</span></label>
                    <input type="text" id="apellidos" name="apellidos" required maxlength="60" 
                           value="<?php echo htmlspecialchars($apellidos); ?>">
                    <?php if (isset($errores['apellidos'])): ?>
                        <span class="error-message">⚠️ <?php echo $errores['apellidos']; ?></span>
                    <?php endif; ?>
                </div>
            </div>

            <div class="row">
                <div class="col">
                    <label for="fecha_nacimiento">Fecha de nacimiento <span>*</span></label>
                    <input type="date" id="fecha_nacimiento" name="fecha_nacimiento" required 
                           min="<?php echo $fecha_minima_nac; ?>" max="<?php echo $fecha_maxima_nac; ?>"
                           value="<?php echo htmlspecialchars($fecha_nacimiento); ?>">
                    <?php if (isset($errores['fecha_nacimiento'])): ?>
                        <span class="error-message">⚠️ <?php echo $errores['fecha_nacimiento']; ?></span>
                    <?php else: ?>
                        <span class="help-text">Edad permitida: 15 a 30 años</span>
                    <?php endif; ?>
                </div>
                <div class="col">
                    <label>Sexo <span>*</span></label>
                    <div class="radio-group">
                        <label class="radio-option">
                            <input type="radio" name="sexo" value="F" required <?php echo ($sexo === 'F') ? 'checked' : ''; ?>> Femenino
                        </label>
                        <label class="radio-option">
                            <input type="radio" name="sexo" value="M" required <?php echo ($sexo === 'M') ? 'checked' : ''; ?>> Masculino
                        </label>
                    </div>
                    <?php if (isset($errores['sexo'])): ?>
                        <span class="error-message">⚠️ <?php echo $errores['sexo']; ?></span>
                    <?php endif; ?>
                </div>
            </div>

            <div class="section-title">● Contacto</div>
            
            <div class="row">
                <div class="col">
                    <label for="telefono">Teléfono <span>*</span></label>
                    <input type="tel" id="telefono" name="telefono" placeholder="####-####" required 
                           pattern="[67]\d{3}-\d{4}" title="Debe iniciar con 6 o 7 y tener formato ####-####"
                           value="<?php echo htmlspecialchars($telefono); ?>">
                    <?php if (isset($errores['telefono'])): ?>
                        <span class="error-message">⚠️ <?php echo $errores['telefono']; ?></span>
                    <?php endif; ?>
                </div>
                <div class="col">
                    <label for="correo">Correo electrónico</label>
                    <input type="email" id="correo" name="correo" 
                           value="<?php echo htmlspecialchars($correo); ?>">
                    <?php if (isset($errores['correo'])): ?>
                        <span class="error-message">⚠️ <?php echo $errores['correo']; ?></span>
                    <?php endif; ?>
                </div>
            </div>

            <div class="section-title">● Datos Académicos y Económicos</div>
            
            <div class="row">
                <div class="col">
                    <label for="institucion_estudio">Institución donde estudias <span>*</span></label>
                    <input type="text" id="institucion_estudio" name="institucion_estudio" required maxlength="100"
                           value="<?php echo htmlspecialchars($institucion_estudio); ?>">
                    <?php if (isset($errores['institucion_estudio'])): ?>
                        <span class="error-message">⚠️ <?php echo $errores['institucion_estudio']; ?></span>
                    <?php endif; ?>
                </div>
            </div>

            <div class="row">
                <div class="col">
                    <label for="promedio">Promedio <span>*</span></label>
                    <input type="number" id="promedio" name="promedio" step="0.01" min="6.00" max="10.00" required
                           value="<?php echo htmlspecialchars($promedio_raw); ?>">
                    <?php if (isset($errores['promedio'])): ?>
                        <span class="error-message">⚠️ <?php echo $errores['promedio']; ?></span>
                    <?php else: ?>
                        <span class="help-text">Rango: 6.00 — 10.00</span>
                    <?php endif; ?>
                </div>
                <div class="col">
                    <label for="ingreso_familiar">Ingreso familiar <span>*</span></label>
                    <input type="number" id="ingreso_familiar" name="ingreso_familiar" step="0.01" min="0" max="9999.99" required
                           value="<?php echo htmlspecialchars($ingreso_familiar_raw); ?>">
                    <?php if (isset($errores['ingreso_familiar'])): ?>
                        <span class="error-message">⚠️ <?php echo $errores['ingreso_familiar']; ?></span>
                    <?php else: ?>
                        <span class="help-text">Máx: $9,999.99</span>
                    <?php endif; ?>
                </div>
                <div class="col">
                    <label for="id_tipo">Tipo de beca <span>*</span></label>
                    <select id="id_tipo" name="id_tipo" required>
                        <option value="" disabled <?php echo empty($id_tipo) ? 'selected' : ''; ?>>Selecciona una opción</option>
                        <?php 
                        foreach ($tipos_beca as $row) {
                            $selected = ($id_tipo == $row['id_tipo']) ? 'selected' : '';
                            echo "<option value='" . $row['id_tipo'] . "' $selected>" 
                                 . htmlspecialchars($row['nombre']) 
                                 . " — $" . number_format($row['monto_mensual'], 2) 
                                 . "/mes (Cupos: " . $row['cupo_anual'] . ")</option>";
                        }
                        ?>
                    </select>
                    <?php if (isset($errores['id_tipo'])): ?>
                        <span class="error-message">⚠️ <?php echo $errores['id_tipo']; ?></span>
                    <?php endif; ?>
                </div>
            </div>

           <div class="actions">
                <button type="button" class="btn btn-clean" onclick="limpiarFormulario()">Limpiar</button>
                <button type="submit" class="btn btn-submit">Enviar Inscripción</button>
            </div>
        </form>
    </div>
</div>
<script>
function limpiarFormulario() {
    // buscar formulario en la pagina
    const formulario = document.querySelector('form');
    formulario.reset();
    
    // todos los inputs de texto, correo, tel, numero y fecha queden vacios
    const inputs = formulario.querySelectorAll('input[type="text"], input[type="email"], input[type="tel"], input[type="number"], input[type="date"]');
    inputs.forEach(input => {
        input.value = '';
    });
    
    //el selector de becas vuelva a la opción por defecto
    const select = formulario.querySelector('select');
    if (select) {
        select.selectedIndex = 0;
    }
    
    // deseleccionamos los botones de tipo Radio (Sexo)
    const radios = formulario.querySelectorAll('input[type="radio"]');
    radios.forEach(radio => {
        radio.checked = false;
    });

    // ocultar visualmente los mensajes de error que estuvieran activos
    const errores = formulario.querySelectorAll('.error-message');
    errores.forEach(error => {
        error.style.display = 'none';
    });
}
</script>
</body>
</html>