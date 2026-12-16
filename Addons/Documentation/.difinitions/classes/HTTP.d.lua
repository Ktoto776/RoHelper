---@diagnostic disable: missing-return

---@class HTTP
local HTTP={}

--[[Получение данных по URL, возвращает ошибку если код запроса не равен 2**]]
---@param URL string #URL-адрес, по которому должен быть выполнен запрос
---@return string response #Данные, полученные с этого запроса
function HTTP:Fetch(URL)end

--[[Отправляет GET-запрос на сервер]]
---@param URL string #URL-адрес, по которому должен быть выполнен запрос
---@param Headers {Accept:string,Accept-Charset:string,Accept-Encoding:string,Accept-Language:string,Authorization:string,Cache-Control:string,Connection:string,Content-Type:string,Content-Length:number,Cookie:string,Date:string,Expect:string,Forwarded:string,From:string,Host:string,If-Match:string,If-Modified-Since:string,If-None-Match:string,If-Range:string,If-Unmodified-Since:string,Max-Forwards:number,Origin:string,Pragma:string,Proxy-Authorization:string,Range:string,Referer:string,TE:string,User-Agent:string,Via:string,X-Requested-With:string,X-Forwarded-For:string,X-Forwarded-Host:string,X-Forwarded-Proto:string,X-Custom-Header:string,[string]:string?}? #Заголовки для этого запроса
---@param Timeout number? #Время, через которое произойдёт отмена запроса(секунды)
---@return HTTPResponse response #Ответ
function HTTP:GetAsync(URL,Headers,Timeout)end

--[[Отправляет GET-запрос на сервер]]
---@param URL string #URL-адрес, по которому должен быть выполнен запрос
---@param Content string #Данные, которые отправятся в http post запросе
---@param Headers {Accept:string,Accept-Charset:string,Accept-Encoding:string,Accept-Language:string,Authorization:string,Cache-Control:string,Connection:string,Content-Type:string,Content-Length:number,Cookie:string,Date:string,Expect:string,Forwarded:string,From:string,Host:string,If-Match:string,If-Modified-Since:string,If-None-Match:string,If-Range:string,If-Unmodified-Since:string,Max-Forwards:number,Origin:string,Pragma:string,Proxy-Authorization:string,Range:string,Referer:string,TE:string,User-Agent:string,Via:string,X-Requested-With:string,X-Forwarded-For:string,X-Forwarded-Host:string,X-Forwarded-Proto:string,X-Custom-Header:string,[string]:string?}? #Заголовки для этого запроса
---@param Timeout number? #Время, через которое произойдёт отмена запроса(секунды)
---@return HTTPResponse response #Ответ
function HTTP:PostAsync(URL,Content,Headers,Timeout)end