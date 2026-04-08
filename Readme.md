# Todo API - Practical Assessment

You may use **any AI tools** you normally use (Cursor, GitHub Copilot, Claude, ChatGPT, etc.).

**Task (60-75 minutes):**

1. Implement the `MarkCompleteAsync` method properly in `InMemoryTodoService.cs` (set `CompletedAt` to current UTC time).
2. Improve the PATCH `/complete` endpoint with better error handling and response.
3. Fix the 2 failing tests in the Tests project.
4. Add **at least 2 new tests** for the complete feature (including edge case: non-existent ID).
5. (Bonus) Add basic input validation using DataAnnotations or manual checks.

Run the app (`dotnet run`) and test with Swagger or tools like Postman/REST Client.

Be ready to explain:
- Your AI prompts and why you accepted/rejected suggestions
- Trade-offs you made
- How you would improve this for production (e.g., real DB, logging, proper DTOs)
