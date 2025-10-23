// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

try
{
	HttpClient httpClient = new HttpClient();
	HttpResponseMessage response = await httpClient.GetAsync("https://localhost:7178/api/product");
	if (response.IsSuccessStatusCode)
	{
		string jsonStr = await response.Content.ReadAsStringAsync();
        Console.WriteLine(jsonStr);
	}
}
catch (Exception ex)
{
	Console.WriteLine(ex.ToString());
}

Console.ReadLine();