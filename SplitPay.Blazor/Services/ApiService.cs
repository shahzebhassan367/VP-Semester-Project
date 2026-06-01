using System.Net.Http.Json;
using SplitPay.Shared.Models;

namespace SplitPay.Blazor.Services;

public class ApiService
{
    private readonly HttpClient _http;
    public ApiService(HttpClient http) => _http = http;

    // Auth
    public Task<User?> Login(string email, string password) =>
        _http.PostAsJsonAsync("api/auth/login", new { email, password })
             .ContinueWith(t => t.Result.Content.ReadFromJsonAsync<User>().Result);

    public Task Register(User user) =>
        _http.PostAsJsonAsync("api/auth/register", user);

    // Groups
    public Task<List<Group>?> GetGroups() =>
        _http.GetFromJsonAsync<List<Group>>("api/groups");

    public Task<Group?> CreateGroup(Group g) =>
        _http.PostAsJsonAsync("api/groups", g)
             .ContinueWith(t => t.Result.Content.ReadFromJsonAsync<Group>().Result);

    public Task JoinGroup(string code, int userId) =>
        _http.PostAsJsonAsync($"api/groups/join/{code}", userId);

    // Expenses
    public Task<List<Expense>?> GetExpenses(int groupId) =>
        _http.GetFromJsonAsync<List<Expense>>($"api/expenses/group/{groupId}");

    public Task AddExpense(Expense e) =>
        _http.PostAsJsonAsync("api/expenses", e);

    public Task DeleteExpense(int id) =>
        _http.DeleteAsync($"api/expenses/{id}");

    // Contributions
    public Task<List<Contribution>?> GetContributions(int expenseId) =>
        _http.GetFromJsonAsync<List<Contribution>>($"api/contributions/expense/{expenseId}");

    public Task AddContribution(Contribution c) =>
        _http.PostAsJsonAsync("api/contributions", c);
}