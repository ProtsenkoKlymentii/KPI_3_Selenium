# Лабораторна робота №3 — Selenium WebDriver (варіант 4)

Автоматизовані тести сторінок https://the-internet.herokuapp.com на C# (xUnit + Selenium WebDriver 4).

| № | Сторінка | Тест |
|---|----------|------|
| 1 | Add/Remove Elements | Test01_AddRemoveElements_AddsAndDeletesButtons |
| 2 | Checkboxes | Test02_Checkboxes_ClickTogglesState |
| 3 | Dropdown | Test03_Dropdown_SelectsOption |
| 4 | Inputs | Test04_Inputs_AcceptsOnlyNumbersAndArrowIncrements |
| 5 | Status Codes | Test05_StatusCodes_OpensPageFor404 |
| 6 | Drag and Drop | Test06_DragAndDrop_SwapsColumns |
| 7 | Shifting Content | Test07_ShiftingContent_MenuItemsStayVisible |
| 8 | Geolocation | Test08_Geolocation_ShowsEmulatedCoordinates |
| 9 | JavaScript Errors | Test09_JavaScriptError_OnloadFunctionThrows |
| 10 | Exit Intent | Test10_ExitIntent_ShowsAndClosesModal |

## Запуск

Потрібні .NET 9 SDK і Google Chrome. ChromeDriver завантажується автоматично (Selenium Manager).

```
dotnet test
```

або у Visual Studio: Test → Run All Tests.

Без вікна браузера: `HEADLESS=1 dotnet test` (PowerShell: `$env:HEADLESS="1"; dotnet test`).

Скріншоти результатів зберігаються в `HerokuappTests/bin/Debug/net9.0/Screenshots`.
