# FizzBuzz Detector

C#/.NET class library implementing `FizzBuzzDetector` with `xUnit` unit tests.

## Project Structure
- `src/FizzBuzz/` — Core implementation (`FizzBuzzDetector` and result model)
- `tests/FizzBuzz.Tests/` — `xUnit` unit tests covering validation, replacements, and overlap counts

## Notes
- This solution focuses on the main logic: replacing words (`Fizz`, `Buzz`, `FizzBuzz`), counting them, and validating input.
- Original spaces, punctuation, and line breaks are not kept in the final output — words are joined with a single space.

## How to Run Tests
```bash
dotnet restore
dotnet test
