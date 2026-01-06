@echo off
echo Opening Menu Muse Restaurant Website...
echo.
echo Main website: http://localhost:8080/
echo Test page: http://localhost:8080/test-runtime.html
echo.
start http://localhost:8080/
timeout /t 2 /nobreak >nul
start http://localhost:8080/test-runtime.html
echo.
echo Both pages should now be open in your browser!
echo Press any key to exit...
pause >nul