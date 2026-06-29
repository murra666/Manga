using Manga.Models;

namespace Manga.ApplicationData
{
    public static class AppConnect
    {
        public static AnimeMangaEntities model01 { get; } = new AnimeMangaEntities();
        public static User CurrentUser { get; set; }

        public static bool IsAdmin => CurrentUser?.Role?.Name == "Менеджер" || CurrentUser?.Role?.Name == "Администратор" || CurrentUser?.RoleID == 1;
    }
}
