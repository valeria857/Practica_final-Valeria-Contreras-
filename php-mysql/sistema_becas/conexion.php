<?php

//datos del servidor local
$servidor   = "localhost";
$usuario    = "root";
$password   = "";
$base_datos = "sistema_becas"; 

try {
    //conexiOn PDO a la base de datos
    $pdo = new PDO("mysql:host=$servidor;dbname=$base_datos;charset=utf8mb4", $usuario, $password);
    
    // modo de errores para que si algo falla nos avise de inmediato
    $pdo->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);

} catch (PDOException $error) {
    die("Error de conexión a la base de datos: " . $error->getMessage());
}
