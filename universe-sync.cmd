@echo off
rem Fills the Universe project (Universe\, its own git repo, never part of DNA-AND's) with what builds the universe and
rem only its own documents: the source, the content, the installer, its readme, how-to-build, players' readme and credits,
rem and its own build and release scripts. DNA-AND's design notes, TODO, wiki and workflow files never go there.
setlocal
set U=%~dp0Universe
rem Unity Universe works in these same files: refuse while Universe holds work DNA-AND has not pulled back
rem (Unity\tools\universe-sync-guard.cjs pull brings it back; Unity\README.md is the protocol between the two)
if exist "%~dp0Unity\tools\universe-sync-guard.cjs" (
  node "%~dp0Unity\tools\universe-sync-guard.cjs" check || exit /b 1
)
if not exist "%U%" mkdir "%U%"
if exist "%U%\src" rmdir /s /q "%U%\src"
if exist "%U%\content" rmdir /s /q "%U%\content"
if exist "%U%\installer" rmdir /s /q "%U%\installer"
xcopy /e /i /q /y "%~dp0src" "%U%\src" > nul
xcopy /e /i /q /y "%~dp0content" "%U%\content" > nul
rem the game's own content (ages, civilizations, gods) is DNA-AND's, never the universe's: a universe devoid of life
if exist "%U%\content\game" rmdir /s /q "%U%\content\game"
rem and the game's own code (souls, powers, players) likewise
if exist "%U%\src\game" rmdir /s /q "%U%\src\game"
rem and life, code and content: Universe is a universe devoid of life (its sims use the seam, src/sim/IWorldLife.cs, with NoLife)
if exist "%U%\src\life" rmdir /s /q "%U%\src\life"
if exist "%U%\content\life" rmdir /s /q "%U%\content\life"
xcopy /e /i /q /y "%~dp0installer" "%U%\installer" > nul
rem the Uni Vs Matics reference (the equations and the builders the .c97 clip is ported from) travels with the program's source
if exist "%U%\reference" rmdir /s /q "%U%\reference"
xcopy /e /i /q /y "%~dp0reference" "%U%\reference" > nul
rem the web player (our own page that plays a .cdf97w in a browser or as a Discord Activity)
if exist "%U%\web" rmdir /s /q "%U%\web"
xcopy /e /i /q /y "%~dp0web" "%U%\web" > nul
if not exist "%U%\docs" mkdir "%U%\docs"
copy /y "%~dp0docs\release\UNIVERSE-README.md" "%U%\README.md" > nul
copy /y "%~dp0docs\release\UNIVERSE-HOW-TO-BUILD.md" "%U%\docs\HOW-TO-BUILD.md" > nul
copy /y "%~dp0docs\release\UNIVERSE-GUIDE.md" "%U%\docs\GUIDE.md" > nul
copy /y "%~dp0docs\release\UNIVERSE-COMPARED.md" "%U%\docs\COMPARED.md" > nul
copy /y "%~dp0docs\release\UNIVERSE-LINUX.md" "%U%\docs\LINUX.md" > nul
if not exist "%U%\linux" mkdir "%U%\linux"
copy /y "%~dp0linux\run.sh" "%U%\linux\run.sh" > nul
copy /y "%~dp0docs\release\universe\README.txt" "%U%\docs\README.txt" > nul
copy /y "%~dp0docs\release\universe\CREDITS.md" "%U%\CREDITS.md" > nul
if not exist "%U%\docs\img" mkdir "%U%\docs\img"
xcopy /e /i /q /y "%~dp0docs\release\universe\img" "%U%\docs\img" > nul
if not exist "%U%\docs\media" mkdir "%U%\docs\media"
xcopy /e /i /q /y "%~dp0docs\release\universe\media" "%U%\docs\media" > nul
if not exist "%U%\docs\in-game" mkdir "%U%\docs\in-game"
copy /y "%~dp0docs\release\IN-GAME-DOCS.md" "%U%\docs\in-game\DOCS.md" > nul
copy /y "%~dp0docs\release\IN-GAME-ABOUT.md" "%U%\docs\in-game\ABOUT.md" > nul
copy /y "%~dp0docs\release\IN-GAME-README.md" "%U%\docs\in-game\README.md" > nul
copy /y "%~dp0docs\release\IN-GAME-HOW-IT-WORKS.md" "%U%\docs\in-game\HOW-IT-WORKS.md" > nul
copy /y "%~dp0docs\release\LICENSE.txt" "%U%\LICENSE.txt" > nul
copy /y "%~dp0docs\release\PRIVACY.txt" "%U%\PRIVACY.txt" > nul
copy /y "%~dp0docs\release\universe\build.cmd" "%U%\build.cmd" > nul
copy /y "%~dp0docs\release\universe\release.cmd" "%U%\release.cmd" > nul
rem DNA-AND's own tooling and icon stay out of it
if exist "%U%\installer\universe-names.ps1" del "%U%\installer\universe-names.ps1"
if exist "%U%\installer\dna-and.ico" del "%U%\installer\dna-and.ico"
rem its own name throughout its code and content (namespace, file headers, content labels), never DNA-AND's
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0installer\universe-names.ps1" "%U%" || exit /b 1
rem the Universe project keeps its own .gitignore, .claude/, wiki/ and workflow docs: never written over from here
if not exist "%U%\.gitignore" (> "%U%\.gitignore" echo build/)
findstr /x /c:"release/" "%U%\.gitignore" > nul || >> "%U%\.gitignore" echo release/
if exist "%~dp0Unity\tools\universe-sync-guard.cjs" node "%~dp0Unity\tools\universe-sync-guard.cjs" mark-synced
echo Universe synced into %U%
