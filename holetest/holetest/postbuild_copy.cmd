@echo off
setlocal
set "SOLUTION_DIR=%~1"
set "CONFIG_NAME=%~2"
set "TARGET_DIR=%~3"

if exist "%SOLUTION_DIR%..\..\CL-NavigatorN_1_7_0_0\lib\x86\*.dll" (
    copy /B /Y "%SOLUTION_DIR%..\..\CL-NavigatorN_1_7_0_0\lib\x86\*.dll" "%TARGET_DIR%" >nul 2>&1
)

if exist "%SOLUTION_DIR%..\..\SPiiPlus .NET Library\ACS.SPiiPlusNET.dll" (
    copy /B /Y "%SOLUTION_DIR%..\..\SPiiPlus .NET Library\ACS.SPiiPlusNET.dll" "%TARGET_DIR%" >nul 2>&1
)

set "BRIDGE_DIR=%SOLUTION_DIR%..\LineFitBridge\bin\x64\%CONFIG_NAME%"
if exist "%BRIDGE_DIR%\LineFitBridge.exe" copy /B /Y "%BRIDGE_DIR%\LineFitBridge.exe" "%TARGET_DIR%" >nul 2>&1
if exist "%BRIDGE_DIR%\HoleLineFit.dll" copy /B /Y "%BRIDGE_DIR%\HoleLineFit.dll" "%TARGET_DIR%" >nul 2>&1
if exist "%BRIDGE_DIR%\MWArray.dll" copy /B /Y "%BRIDGE_DIR%\MWArray.dll" "%TARGET_DIR%" >nul 2>&1

set "HOLEFIT_DIR=%SOLUTION_DIR%..\..\mat\算法\直线拟合\HoleLineFitDll"
if exist "%HOLEFIT_DIR%\HoleLineFit.dll" copy /B /Y "%HOLEFIT_DIR%\HoleLineFit.dll" "%TARGET_DIR%" >nul 2>&1

if exist "D:\software for science\MATLAB\R2024a\toolbox\dotnetbuilder\bin\win64\v4.0\MWArray.dll" (
    copy /B /Y "D:\software for science\MATLAB\R2024a\toolbox\dotnetbuilder\bin\win64\v4.0\MWArray.dll" "%TARGET_DIR%" >nul 2>&1
)

exit /b 0
