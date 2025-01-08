@echo off
chcp 65001 > nul
title Mantenimiento del PC - Menú Interactivo

:inicio
cls
echo =================================
echo      MANTENIMIENTO DEL PC
echo =================================
echo 1. Limpiar archivos temporales
echo 2. Liberar caché DNS
echo 3. Desfragmentar disco duro
echo 4. Generar informe del sistema
echo 5. Buscar y eliminar malware
echo 6. Vaciar la  papelera de reciclaje
echo 7. Copia seguridad
echo 8. Salir
echo =================================
set /p opcion="Selecciona una opción (1-6): "

if "%opcion%"=="1" goto limpiar_temporales
if "%opcion%"=="2" goto limpiar_dns
if "%opcion%"=="3" goto desfregmanter
if "%opcion%"=="4" goto generar_informe
if "%opcion%"=="5" goto buscar_malware
if "%opcion%"=="6" goto vaciar_papelera
if "%opcion%"=="7" goto copia_seguridad
if "%opcion%"=="8" goto salir

echo Opcion no valida, intenta de nuevo
pause
goto inicio

:limpiar_temporales
echo Limpiando archivos temporales...
del /s /q %temp%\*.* > nul 2>&1
del /s /q C:\Windows\Temp\*.* > nul 2>&1
echo Archivos temporales eliminados.
pause
goto inicio

:liberar_dns
echo Liberando caché DNS...
ipconfig /flushdns
echo Caché DNS liberada.
pause
goto inicio

:desfragmentar
echo Iniciando desfragmentación del disco duro...
defrag C: /U /V
echo Proceso de desfragmentación completado.
pause
goto inicio

:generar_informe
echo Generando informe del sistema...
systeminfo > %userprofile%\Desktop\InformeSistema.txt
echo Informe generado en el escritorio como "InformeSistema.txt".
pause
goto inicio

:buscar_malware
echo Iniciando búsqueda de malware...
set /p confirmar="¿Deseas usar Windows Defender para buscar malware? (s/n): "
if /I "%confirmar%"=="s" (
    echo Ejecutando escaneo completo. Esto puede tardar varios minutos...
    start /b cmd /c "%ProgramFiles%\Windows Defender\MpCmdRun.exe" -Scan -ScanType 2 > %temp%\FullScanOutput.txt
    echo Escaneando... Por favor espera.
    timeout /t 10 > nul
    echo Comprobando resultados...
    type %temp%\FullScanOutput.txt
    echo Resultados guardados en: %temp%\FullScanOutput.txt
) else (
    echo Escaneo omitido.
)
pause
goto inicio

:vaciar_papelera
echo Vaciando la papelera de reciclaje...
rd /s /q %systemdrive%\$Recycle.Bin
if errorlevel 1 (
    echo Hubo un problema al vaciar la papelera. ¿Estás ejecutando como administrador?
) else (
    echo Papelera de reciclaje vaciada con éxito. 🗑️
)
pause
goto inicio

:copia_seguridad
echo Iniciando copia de seguridad...
set /p origen="Introduce la ruta de la carpeta a respaldar: "
set /p destino="Introduce la ruta de destino para la copia de seguridad: "
xcopy "%origen%" "%destino%" /E /H /C /I
echo Copia de seguridad completada.
pause
goto inicio

:vaciar_papelera
echo Vaciando la papelera de reciclaje...
rd /s /q %systemdrive%\$Recycle.Bin
if errorlevel 1 (
    echo Hubo un problema al vaciar la papelera. ¿Estás ejecutando como administrador?
) else (
    echo Papelera de reciclaje vaciada con éxito. 🗑️
)
pause
goto inicio

:salir
echo Saliendo del programa. ¡Gracias por usar el Mantenimiento del PC!
pause
exit