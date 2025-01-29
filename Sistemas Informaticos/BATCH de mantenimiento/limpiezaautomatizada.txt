@echo off
:: Muestra un mensaje de inicio
echo Iniciando mantenimiento del sistema...
echo =====================================

:: Ejecuta el CheckDisk
echo Ejecutando CheckDisk en C:...
chkdsk C: /f /r

:: Ejecuta el Liberador de espacio en disco
echo Ejecutando Cleanmgr...
cleanmgr /sagerun:1

:: Finaliza con un mensaje
echo Mantenimiento completo.
pause
