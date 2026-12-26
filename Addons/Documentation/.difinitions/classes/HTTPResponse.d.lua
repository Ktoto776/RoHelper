---@class HTTPResponse
---@field Content string#Контент, полученный в результате этого запроса
---@field Headers {Allow:string?,Cache-Control:string?,Content-Disposition:string?,Content-Encoding:string?,Content-Language:string?,Content-Length:number,Content-Location:string?,Content-Range:string?,Content-Type:string?,ETag:string?,Expires:string?,Last-Modified:string?,Location:string?,Retry-After:number,Server:string?,Set-Cookie:string?,Vary:string?,WWW-Authenticate:string?,[string]:string?}?#Заголовки ответа
---@field ReasonPhrase string?#Имя кода с сервера
---@field isOk boolean#Был ли запрос успешен
---@field statusCode number#Статус код запроса
---@field statusName string#Имя статуса по его коду
local HTTPResponse={}