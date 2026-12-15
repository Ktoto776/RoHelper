---@diagnostic disable: missing-return

---@class ColorCreator
---@field Transparent Color#Полностью прозрачный цвет
local ColorCreator={}

--[[Создаёт цвет]]
---@param R number #Красный в диапазоне [0-1]
---@param G number #Зелёный в диапазоне [0-1]
---@param B number #Синий в диапазоне [0-1]
---@param Alpha number? #Альфа (Не прозрачность) [0-1] (по умолчанию = 1)
---@return Color color
function ColorCreator.new(R,G,B,Alpha)end

--[[Создаёт цвет по RGB (+ Прозрачность)]]
---@param R number #Красный в диапазоне [0-255]
---@param G number #Зелёный в диапазоне [0-255]
---@param B number #Синий в диапазоне [0-255]
---@param Alpha number? #Альфа (Не прозрачность) [0-255] (по умолчанию = 255)
---@return Color color
function ColorCreator.fromRGB(R,G,B,Alpha)end