<?php
// Capturamos el ID de aspirante generado por la base de datos
$id_aspirante = isset($_GET['id']) ? intval($_GET['id']) : 0;
?>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>¡Inscripción Exitosa!</title>
    <link href="https://fonts.googleapis.com/css2?family=Roboto:wght@300;400;500;700&display=swap" rel="stylesheet">
    <link rel="stylesheet" href="estilos.css">
</head>
<body>
<div class="container" style="text-align: center; margin-top: 100px;">
    <div style="background-color: #f0fdf4; border: 1px solid #bbf7d0; padding: 40px; border-radius: 8px; box-shadow: 0 4px 6px rgba(0,0,0,0.05);">
        <h1 style="color: #16a34a; margin-bottom: 10px;">¡Inscripción Completada con Éxito!</h1>
        <p style="color: #4b5563; font-size: 16px;">Tu postulación ha sido recibida correctamente.</p>
        <p style="margin-top: 20px; font-size: 18px;">Código Único de Registro: <strong>#<?php echo $id_aspirante; ?></strong></p>
        
        <br><br>
        <a href="inscripcion.php" class="btn btn-submit" style="text-decoration: none; padding: 12px 24px; display: inline-block;">
            Volver al Formulario
        </a>
    </div>
</div>
</body>
</html>