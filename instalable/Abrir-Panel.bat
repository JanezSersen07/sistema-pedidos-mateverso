@echo off
chcp 65001 >nul
title Panel Mateverso
cd /d "%~dp0"
echo Iniciando el panel de Mateverso...
echo Se abre solo en tu navegador. Cuando termines, cerra esta ventana.
echo.
PanelMateverso.exe
echo.
echo El panel se cerro. Si hubo un error, copialo o sacale una captura.
pause
