@echo off
set BASE=C:\Dados\@github\kleberpoliveira\web-controle-financeiro

rem Posicao (x,y) = canto superior esquerdo da janela. Tamanho = colunas,linhas
rem Monitor 2 (principal): X = 0
rem Monitor 3 (esquerda do principal): X = -1920
rem Monitor 1 (notebook): X = -3840
set FRONT_POS=-3840,0
set FRONT_SIZE=100,10
set API_POS=-3540,150
set API_SIZE=100,25

start "" wt --pos %FRONT_POS% --size %FRONT_SIZE% -d "%BASE%\Front" cmd /k server_python.bat
start "" wt --pos %API_POS% --size %API_SIZE% -d "%BASE%\ApiControleFinanceiro" cmd /k dotnet_watch_run.bat

exit