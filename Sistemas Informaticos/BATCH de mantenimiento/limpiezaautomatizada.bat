@echo off
echo Iniciando mantenimiento...
CHKDSK C: /f
echo Limpieza de archivos temporales...
DEL /Q C:\Temp\*.*
echo Mantenimiento completado.
exit
