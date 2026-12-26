---@diagnostic disable: inject-field
---@diagnostic disable: missing-return

---@class Script
---@field Author string#Автор скрипта (если неизвестен ="unknown")
---@field DisplayName string#Отображаемое имя скрипта
---@field Id string#ID скрипта
---@field Name string#Имя скрипта
---@field RoHelperBuild number#Номер сборки RoHelper
---@field permissions Permissions#Разрешения скрипта
---@field settings {[string]:{[string]:Setting}}#Таблица настроек, где 1 слой - группы, а второй уже сами настройки
local Script={}

--[[Показывает диалоговое окно ошибки с текстом, и ждёт ответа пользователя]]
---@param text string #Текст окна
---@param caption string? #Заголовок окна
function Script:ShowErrorMessageBox(text,caption)end

--[[Показывает диалоговое окно с текстом, и ждёт ответа пользователя]]
---@param text string #Текст окна
---@param caption string? #Заголовок окна
function Script:ShowMessageBox(text,caption)end

--[[Показывает диалоговое окно пердупреждения с текстом, и ждёт ответа пользователя]]
---@param text string #Текст окна
---@param caption string? #Заголовок окна
function Script:ShowWarnMessageBox(text,caption)end


---@diagnostic disable-next-line: undefined-doc-name
---@type Event
Script.addonSettingsChanged = {}
---Параллельно подключиться к событию
---@param callback fun(settingsGroupName: string,settingName: string,value: any)
function Script.addonSettingsChanged:Connect(callback) end
---Параллельно подключиться к событию, но на 1 запуск
---@param callback fun(settingsGroupName: string,settingName: string,value: any)
function Script.addonSettingsChanged:Once(callback) end
---Подождать пока запустится событие
---@return string settingsGroupName #Название группы настроек
---@return string settingName #Название настройки
---@return any value #Новое значение этой настройки
function Script.addonSettingsChanged:Wait() end

--[[Возвращает окно]]
--* **[Требуются разрешения: create.window]** 
---@param windowName string #Имя окна, Основное имя окна обычно ''
---@return Window? window #Новое окно, если разрешение не выдано => вернёт nil
function Script:createWindow(windowName)end

--[[Возвращает HTTP сервис, выкидывает ошибку если разрешение не выдано]]
--* **[Требуются разрешения пользователя: network]** 
---@return HTTP window #HTTP сервис
function Script:getHTTPService()end

--[[Возвращает кнопку в трее]]
--* **[Требуются разрешения: ]** 
---@return TrayButton? trayButton #Кнопка в меню трея, если разрешение не выдано => вернёт nil
function Script:getTrayMenuButton()end