@echo off
title Script de Bienvenida
echo Bienvenido al sistema.
set /p nombre="Introduce tu nombre: "

if "%nombre%"=="Admin" (
    echo Hola, Administrador!
    title Administrador
) else (
    echo Hola, %nombre%.
)

pause
cls
exit