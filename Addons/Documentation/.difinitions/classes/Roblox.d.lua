---@diagnostic disable: missing-return

---@class Roblox
---@field Experience ExperienceAPI#API роблокса для работы с играми. Если нету разрешения, будет равен nil | **[Требуются разрешения: roblox-api.experience]** 
---@field UserId string#UserId пользователя(если не был установлен =''), nil если нету разрешения | **[Требуются разрешения: roblox.userId]** 
---@field Users UsersAPI#API роблокса для работы с игроками. Если нету разрешения, будет равен nil | **[Требуются разрешения: roblox-api.users]** 
---@field joinedGameData JoinedGameData#Данные сервера на котором находится игрок, если нету разрешения будет =nil | **[Требуются разрешения: roblox.joined_game]** 
---@field logReader LogReader#Класс для чтения логов
local Roblox={}

--[[Заходит в игру через deeplink]]
--* **[Требуются разрешения пользователя: roblox.join_game]** 
---@overload fun(self:Roblox,placeId:string,jobId:string)
---@param joinData JoinServerData #Данные для присоедининения к серверу
function Roblox:joinToServer(joinData)end