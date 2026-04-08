using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TodoApi.Models;
using Xunit;
using FluentAssertions;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace TodoApi.Tests;

// This uses integration-style tests via WebApplicationFactory
// It spins up the full app in-memory (with the real InMemoryTodoService)
public class TodoEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TodoEndpointsTests(WebApplicationFactory<Program> factory)
    {
        // Optional: Customize the factory if you want to replace services in specific tests
        _client = factory.CreateClient();
    }

}