using CalcApp.Controllers;
using Microsoft.AspNetCore.Mvc;
using RestSharp;
using Xunit;

public class CalcApiTests
{
    // [Fact]
    // public async Task AddApi_Returns200AndSum()
    // {
    //     var client = new RestClient("https://localhost:5171");
    //     var request = new RestRequest("/calc/add", Method.Get);
    //     request.AddParameter("a", 2);
    //     request.AddParameter("b", 3);

    //     var response = await client.ExecuteAsync(request);

    //     Assert.Equal(200, (int)response.StatusCode);
    //     Assert.Contains("result", response.Content);
    // }

    [Theory]
[InlineData(2, 3, 5)]
[InlineData(-1, 1, 0)]
[InlineData(10, 5, 15)]
    public void Add_ReturnExpected(int a,int b,int expected)
    {
        var controller = new CalcController();
        var okResult = controller.Add(a, b) as OkObjectResult;
        // Assert
        Assert.NotNull(okResult);                       // ensure result is OkObjectResult
        var value = okResult!.Value as CalcResultDto;  // cast to DTO

        Assert.NotNull(value);
        Assert.Equal(expected, value!.Result);         // safely access Result
        

    }
}
