using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.JSInterop;

namespace battle_mate.Pages.BattleResult;

public class LocalStorageRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IJSRuntime _jsRuntime;
    private string _optionKey = "combat-options";
    private string _probabilityKey = "probability-chains";

    public LocalStorageRepository(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }
        
    public async Task<CombatOptions> LoadOptions()
    {
        return await GetItem<CombatOptions>(_optionKey) ?? new CombatOptions();
    }
        
    public Task SetOptions(CombatOptions options)
    {
        return SetItem(_optionKey, options);
    }
        
    public async Task<List<ProbabilityChain>> LoadProbabilities()
    {
        return await GetItem<List<ProbabilityChain>>(_probabilityKey) ?? new List<ProbabilityChain>();
    }
        
    public Task SetProbabilities(List<ProbabilityChain> options)
    {
        return SetItem(_probabilityKey, options);
    }

    private async Task<T> GetItem<T>(string key)
    {
        try
        {
            var json = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", key);
            return string.IsNullOrEmpty(json) ? default : JsonSerializer.Deserialize<T>(json, JsonOptions);
        }
        catch (JSException)
        {
            return default;
        }
        catch (JsonException)
        {
            return default;
        }
    }

    private async Task SetItem<T>(string key, T value)
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", key, JsonSerializer.Serialize(value, JsonOptions));
        }
        catch (JSException)
        {
        }
    }
}