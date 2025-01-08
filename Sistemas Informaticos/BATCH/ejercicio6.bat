@echo off
set /p nombre="Introduce tu nombre: "
if "%nombre%"=="Juan" (
    echo Hola, Juan!
) else (
    echo No eres Juan.
)
pause