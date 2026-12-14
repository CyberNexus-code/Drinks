using Drinks.UI.Enums;

namespace Drinks.Services
{
    internal class FavoritesListNavigation
    {
        private int _favoriteIndex;
        public int FavoriteIndex => _favoriteIndex;

        internal NavigationAction HandleKey(ConsoleKey key, int favoriteDrinksCount)
        {
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    HandleNavigation(key, favoriteDrinksCount);
                    return NavigationAction.None;
                case ConsoleKey.DownArrow:
                    HandleNavigation(key, favoriteDrinksCount);
                    return NavigationAction.None;
                case ConsoleKey.Tab:
                    return NavigationAction.SwitchList;
                case ConsoleKey.Enter:
                    return NavigationAction.Select;
            }
            return NavigationAction.None;
        }

        internal void HandleNavigation(ConsoleKey key, int favoriteDrinksCount)
        {
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    _favoriteIndex = Math.Max(0, _favoriteIndex - 1);
                    break;
                case ConsoleKey.DownArrow:
                    _favoriteIndex = Math.Min(favoriteDrinksCount - 1, _favoriteIndex + 1);
                    break;
            }
        }

        internal void Reset()
        {
            _favoriteIndex = 0;
        }
    }
}

