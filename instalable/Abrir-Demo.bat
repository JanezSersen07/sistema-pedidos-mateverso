@echo off
chcp 65001 >nul
title Panel Mateverso (demostracion)
cd /d "%~dp0"
echo Iniciando el panel con datos de ejemplo (inventados)...
echo Se abre solo en tu navegador. Cuando termines, cerra esta ventana.
echo.
PanelMateverso.exe --demo
echo.
echo El panel se cerro. Si hubo un error, copialo o sacale una captura.
pause
