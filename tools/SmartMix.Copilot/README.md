# SmartMix.Copilot (MVP каркас)

Отдельный read-only сервис для пилота «копилот оператора БСУ».

## Что делает сейчас

- `POST /chat` принимает вопрос оператора.
- Простая маршрутизация выбирает read-only инструменты.
- Инструменты читают данные через `ISmartMixReadClient` (сейчас stub).
- `ILLMClient` формирует ответ (сейчас stub, без внешней сети).
- `GET /tools` показывает доступные инструменты.
- `GET /health` для проверки.

## Безопасность

- Нет инструментов записи в PLC/БД/очередь.
- `CopilotOptions.AllowCommands` должен оставаться `false`.
- LLM получает только факты, собранные инструментами.

## Запуск

```powershell
cd SmartMix.Core/tools/SmartMix.Copilot
dotnet run
```

Проверка:

```powershell
Invoke-RestMethod -Method Post -Uri http://localhost:5000/chat -ContentType 'application/json' -Body '{"question":"Почему не стартует заявка 124?"}'
```

## Что заменить для реального пилота

1. `StubSmartMixReadClient` -> HTTP-клиент к `SmartMix.Core.API` (только GET/read endpoints).
2. `StubLlmClient` -> провайдер (Azure OpenAI / OpenAI / локальный Ollama) через `ILLMClient`.
3. Добавить инструменты: `get_recipe`, `get_motohours`, `explain_error_code`, `search_manual`.
4. Добавить audit log (кто спросил, какие tools вызваны, какие источники вернулись).
5. Добавить auth (тот же JWT, что у SmartMix API) и фильтр по правам.
