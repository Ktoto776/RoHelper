---@diagnostic disable: missing-return

---@class HTTP
local HTTP={}

--[[Отправляет DELETE-запрос на сервер]]
---@param URL string #URL-адрес, по которому должен быть выполнен запрос
---@param Headers {Accept:string,Accept-Charset:string,Accept-Encoding:string,Accept-Language:string,Authorization:string,Cache-Control:string,Connection:string,Content-Type:string,Content-Length:number,Cookie:string,Date:string,Expect:string,Forwarded:string,From:string,Host:string,If-Match:string,If-Modified-Since:string,If-None-Match:string,If-Range:string,If-Unmodified-Since:string,Max-Forwards:number,Origin:string,Pragma:string,Proxy-Authorization:string,Range:string,Referer:string,TE:string,User-Agent:string,Via:string,X-Requested-With:string,X-Forwarded-For:string,X-Forwarded-Host:string,X-Forwarded-Proto:string,X-Custom-Header:string,[string]:string?}? #Заголовки для этого запроса
---@param Timeout number? #Время, через которое произойдёт отмена запроса(секунды)
---@param Content string? #Данные, которые отправятся в HTTP DELETE запросе
---@return HTTPResponse response #Ответ
function HTTP:DeleteAsync(URL,Headers,Timeout,Content)end

--[[Отправляет GET-запрос на сервер]]
---@param URL string #URL-адрес, по которому должен быть выполнен запрос
---@param Headers {Accept:string,Accept-Charset:string,Accept-Encoding:string,Accept-Language:string,Authorization:string,Cache-Control:string,Connection:string,Content-Type:string,Content-Length:number,Cookie:string,Date:string,Expect:string,Forwarded:string,From:string,Host:string,If-Match:string,If-Modified-Since:string,If-None-Match:string,If-Range:string,If-Unmodified-Since:string,Max-Forwards:number,Origin:string,Pragma:string,Proxy-Authorization:string,Range:string,Referer:string,TE:string,User-Agent:string,Via:string,X-Requested-With:string,X-Forwarded-For:string,X-Forwarded-Host:string,X-Forwarded-Proto:string,X-Custom-Header:string,[string]:string?}? #Заголовки для этого запроса
---@param Timeout number? #Время, через которое произойдёт отмена запроса(секунды)
---@return HTTPResponse response #Ответ
function HTTP:GetAsync(URL,Headers,Timeout)end

--[[Отправляет PATCH-запрос на сервер]]
---@param URL string #URL-адрес, по которому должен быть выполнен запрос
---@param Content string? #Данные, которые отправятся в HTTP PATCH запросе
---@param Headers {Accept:string,Accept-Charset:string,Accept-Encoding:string,Accept-Language:string,Authorization:string,Cache-Control:string,Connection:string,Content-Type:string,Content-Length:number,Cookie:string,Date:string,Expect:string,Forwarded:string,From:string,Host:string,If-Match:string,If-Modified-Since:string,If-None-Match:string,If-Range:string,If-Unmodified-Since:string,Max-Forwards:number,Origin:string,Pragma:string,Proxy-Authorization:string,Range:string,Referer:string,TE:string,User-Agent:string,Via:string,X-Requested-With:string,X-Forwarded-For:string,X-Forwarded-Host:string,X-Forwarded-Proto:string,X-Custom-Header:string,[string]:string?}? #Заголовки для этого запроса, ('Content-Type' по умолчанию: 'text/plain')
---@param Timeout number? #Время, через которое произойдёт отмена запроса(секунды)
---@return HTTPResponse response #Ответ
function HTTP:PatchAsync(URL,Content,Headers,Timeout)end

--[[Получение данных по URL, возвращает ошибку если код запроса не равен 2**]]
---@param URL string #URL-адрес, по которому должен быть выполнен запрос
---@return string response #Данные, полученные с этого запроса
function HTTP:Fetch(URL)end

--[[Отправляет POST-запрос на сервер]]
---@param URL string #URL-адрес, по которому должен быть выполнен запрос
---@param Content string? #Данные, которые отправятся в HTTP POST запросе
---@param Headers {Accept:string,Accept-Charset:string,Accept-Encoding:string,Accept-Language:string,Authorization:string,Cache-Control:string,Connection:string,Content-Type:string,Content-Length:number,Cookie:string,Date:string,Expect:string,Forwarded:string,From:string,Host:string,If-Match:string,If-Modified-Since:string,If-None-Match:string,If-Range:string,If-Unmodified-Since:string,Max-Forwards:number,Origin:string,Pragma:string,Proxy-Authorization:string,Range:string,Referer:string,TE:string,User-Agent:string,Via:string,X-Requested-With:string,X-Forwarded-For:string,X-Forwarded-Host:string,X-Forwarded-Proto:string,X-Custom-Header:string,[string]:string?}? #Заголовки для этого запроса, ('Content-Type' по умолчанию: 'text/plain')
---@param Timeout number? #Время, через которое произойдёт отмена запроса(секунды)
---@return HTTPResponse response #Ответ
function HTTP:PostAsync(URL,Content,Headers,Timeout)end

--[[Отправляет HEAD-запрос на сервер]]
---@param URL string #URL-адрес, по которому должен быть выполнен запрос
---@param Headers {Accept:string,Accept-Charset:string,Accept-Encoding:string,Accept-Language:string,Authorization:string,Cache-Control:string,Connection:string,Content-Type:string,Content-Length:number,Cookie:string,Date:string,Expect:string,Forwarded:string,From:string,Host:string,If-Match:string,If-Modified-Since:string,If-None-Match:string,If-Range:string,If-Unmodified-Since:string,Max-Forwards:number,Origin:string,Pragma:string,Proxy-Authorization:string,Range:string,Referer:string,TE:string,User-Agent:string,Via:string,X-Requested-With:string,X-Forwarded-For:string,X-Forwarded-Host:string,X-Forwarded-Proto:string,X-Custom-Header:string,[string]:string?}? #Заголовки для этого запроса
---@param Timeout number? #Время, через которое произойдёт отмена запроса(секунды)
---@return HTTPResponse response #Ответ (Контент ='')
function HTTP:HeadAsync(URL,Headers,Timeout)end

--[[Отправляет PUT-запрос на сервер]]
---@param URL string #URL-адрес, по которому должен быть выполнен запрос
---@param Content string? #Данные, которые отправятся в HTTP PUT запросе
---@param Headers {Accept:string,Accept-Charset:string,Accept-Encoding:string,Accept-Language:string,Authorization:string,Cache-Control:string,Connection:string,Content-Type:string,Content-Length:number,Cookie:string,Date:string,Expect:string,Forwarded:string,From:string,Host:string,If-Match:string,If-Modified-Since:string,If-None-Match:string,If-Range:string,If-Unmodified-Since:string,Max-Forwards:number,Origin:string,Pragma:string,Proxy-Authorization:string,Range:string,Referer:string,TE:string,User-Agent:string,Via:string,X-Requested-With:string,X-Forwarded-For:string,X-Forwarded-Host:string,X-Forwarded-Proto:string,X-Custom-Header:string,[string]:string?}? #Заголовки для этого запроса, ('Content-Type' по умолчанию: 'text/plain')
---@param Timeout number? #Время, через которое произойдёт отмена запроса(секунды)
---@return HTTPResponse response #Ответ
function HTTP:PutAsync(URL,Content,Headers,Timeout)end