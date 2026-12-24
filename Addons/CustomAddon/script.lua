while not script.permissions:PermissionRequest("roblox.join_game") do
    task.wait(1)
end

Roblox.logReader.Disconnected:Connect(function(reason)
    print("Disconnect detected! Reason: ",reason)
    Roblox:joinToServer{
        PlaceId=Roblox.joinedGameData.PlaceId,
    }
end)