using System.Net.Http.Json;
using SplitPay.Shared.Models;

namespace SplitPay.Admin;

public partial class Form1 : Form
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://localhost:7021/")
    };

    public Form1()
    {
        InitializeComponent();
    }

    private async void Form1_Load(object sender, EventArgs e)
    {
        await LoadUsers();
        await LoadGroups();
        await LoadExpenses();
    }

    private async Task LoadUsers()
    {
        var users = await _http.GetFromJsonAsync<List<User>>("api/auth/users");
        dataGridViewUsers.DataSource = users;
    }

    private async Task LoadGroups()
    {
        var groups = await _http.GetFromJsonAsync<List<Group>>("api/groups");
        dataGridViewGroups.DataSource = groups;
    }

    private async Task LoadExpenses()
    {
        var expenses = await _http.GetFromJsonAsync<List<Expense>>("api/expenses/group/0");
        dataGridViewExpenses.DataSource = expenses;
    }

    private async void btnRefreshUsers_Click(object sender, EventArgs e)
    {
        await LoadUsers();
    }

    private async void btnRefreshGroups_Click(object sender, EventArgs e)
    {
        await LoadGroups();
    }

    private async void btnRefreshExpenses_Click(object sender, EventArgs e)
    {
        await LoadExpenses();
    }

    private void btnRefreshGroups_Click_1(object sender, EventArgs e)
    {

    }

    private void btnRefreshExpenses_Click_1(object sender, EventArgs e)
    {

    }

    private void btnRefreshUsers_Click_1(object sender, EventArgs e)
    {

    }
}