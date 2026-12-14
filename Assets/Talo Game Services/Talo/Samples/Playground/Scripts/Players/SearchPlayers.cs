using System;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace TaloGameServices.Sample.Playground
{
    public class SearchPlayers : MonoBehaviour
    {
        public InputField inputField;

        public async void OnButtonClick()
        {
            await Search();
        }

        private async Task Search()
        {
            var query = inputField.text;
            if (string.IsNullOrWhiteSpace(query))
            {
                ResponseMessage.SetText("Please enter a query e.g. a player ID, alias identifier or prop value");
                return;
            }

            ResponseMessage.SetText($"Searching for: {query}...");

            PlayersSearchResponse res;
            try
            {
                res = await Talo.Players.Search(query);
            }
            catch (Exception ex)
            {
                ResponseMessage.SetText($"Search failed for: {query} ({ex.Message})");
                return;
            }

            if (res.players.Length == 0)
            {
                ResponseMessage.SetText("No players found");
                return;
            }

            var identifiers = res.players.Select((player) => player.GetAlias());
            var summary = $"Showing {res.players.Length} players: {string.Join(", ", identifiers)}";
            if (!res.isLastPage)
            {
                summary += " (more matches exist)";
            }

            ResponseMessage.SetText(summary);
        }
    }
}
