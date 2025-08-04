using Binance.Net.Clients;
using Binance.Net.Interfaces;

var binanceClient = new BinanceRestClient();

var exchangeInfo = await binanceClient.SpotApi.ExchangeData.GetExchangeInfoAsync();

if (exchangeInfo.Success)
{
    var allPairs = exchangeInfo.Data.Symbols;
    Console.WriteLine($"Всего пар: {allPairs.Count()}");
    foreach (var pair in allPairs.Take(5000))
    {
        Console.WriteLine(pair. Name);
    }
}
else
{
    Console.WriteLine($"Ошибка: {exchangeInfo.Error?.Message}");
}
