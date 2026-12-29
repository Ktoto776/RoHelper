-- From C# classes
print(Color.new(1,1,1).ToString()) --> RoHelper.LuaColor
print(Color.new(1,1,1).GetHashCode()) --> number

print(script.permissions:isPermissionGranted("roblox-api.experience"))
print("!",typeof(Roblox.Experience),Roblox.Experience.Test)

local trayButton = script:getTrayMenuButton()
local window = script:createWindow("")

if not window or not trayButton then error("PERMISSIONS ERROR") end

local size = PixelsSize.fromScreenScale(0.5,0.5)
window.MinimumSize = size
window.BackgroundColor = Color.new(math.random(),math.random(),math.random(),0.1)

print(UI)
local text = UI.CreateTextLabel()
text.Text = "TEST-2"
text.Parent = window
text.Position = UDim2.fromScale(0,0.5)
text.Size = UDim2.fromScale(0.5,0.5)
local text2 = UI.CreateTextLabel()
text2.Text = "TEST-1"
text2.Parent = window
text2.Size = UDim2.fromScale(0.5,0.5)
text2.BackgroundColor = Color.Transparent

local textX = UI.CreateTextLabel()
textX.Text = "TEST-X"
textX.Parent = window
textX.Position = UDim2.fromScale(0.5,0)
textX.Size = UDim2.fromScale(0.5,0.25)
textX.BackgroundColor = Color.new(math.random(),math.random(),math.random())

print(1,tostring(os),1)

trayButton.Clicked:Connect(function()
    print("Tray button click")
    window:Show()
    -- print(tostring(script.permissions:PermissionRequest("roblox.join_game")))
end)

local i = 1
while true do
    task.wait(1)
    i = i+1
    textX.Text = tostring(i)
end

-- while true do
--     task.wait(1)
--     print("LOL")
-- end

-- Roblox.logReader.NewLogLineEvent:Connect(function(log)
--     -- if log.Data~="leaveUGCGameInternal"and not string.find(log.Data,"NoReload") then return end
--     print(("("..log.logLevel..")"..log.logType.." ").."["..log.Sender.."]",log.Data)
-- end)

Roblox.logReader.Joining:Connect(function()
    print("Joining")
end)

Roblox.logReader.Teleported:Connect(function()
    print("Teleported")
end)

Roblox.logReader.Telepoting:Connect(function()
    print("Telepoting")
end)

local joined = Roblox.joinedGameData
Roblox.logReader.Joined:Connect(function()
    print("PlaceId:",joined.PlaceId)
    print("JobId:",joined.JobId)
    print("ServerAddress:",joined.ServerAddress)
    print("isTP:",joined.isTeleported)
end)

while not script.permissions:PermissionRequest("network") do
    print("User is't granted network access. New try in 1 sec")
    task.wait(1)
end local HTTP = script:getHTTPService()
-- print(HTTP:Fetch("https://google.com/lololoo"))

print("Request")
local res = HTTP:PostAsync("https://httpbin.org/delay/1","{}",{
    ["Content-Type"]="application/json"
})

print("Content:",res.Content)
print("StatusCode:",res.statusCode)
print("ReasonPhrase:",res.ReasonPhrase)
print("statusName:",res.statusName)
print("isOk:",res.isOk)
if res.Headers then
    print("\n   HEADERS:")
    for k,v in pairs(res.Headers) do
        print("   ",k..":",v)
    end
end

-- Roblox.logReader.SuccessLeftEvent:Connect(function()
--     print("Why you leave from this server?")
--     task.wait(5)
--     print("Go back!")
--     -- Roblox:joinToServer(joined.PlaceId)
-- end)

Roblox.logReader.Leaving:Connect(function()
    print("Bye-bye")
end)

Roblox.logReader.Disconnected:Connect(function(reason)
    print("I know you has been disconnected with reason:",reason)
end)