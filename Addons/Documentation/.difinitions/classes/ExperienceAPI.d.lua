---@diagnostic disable: missing-return

---@class ExperienceAPI
local ExperienceAPI={}

--[[Получает сервера плейса по ID плейса]]
---@param PlaceID string
---@return table<number,ServerData>? Servers #Сервера в этом плейсе, nil = плейса не существует
function ExperienceAPI:GetServersByPlaceID(PlaceID)end