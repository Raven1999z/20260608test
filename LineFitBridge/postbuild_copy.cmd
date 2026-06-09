@echo off
setlocal
set "TARGET_DIR=%~1"
set "HOLEFIT_DIR=%~dp0..\..\mat\算法\直线拟合\HoleLineFitDll"

if exist "%HOLEFIT_DIR%\HoleLineFit.dll" (
    copy /B /Y "%HOLEFIT_DIR%\HoleLineFit.dll" "%TARGET_DIR%" >nul 2>&1
)

if exist "D:\software for science\MATLAB\R2024a\toolbox\dotnetbuilder\bin\win64\v4.0\MWArray.dll" (
    copy /B /Y "D:\software for science\MATLAB\R2024a\toolbox\dotnetbuilder\bin\win64\v4.0\MWArray.dll" "%TARGET_DIR%" >nul 2>&1
)

exit /b 0
