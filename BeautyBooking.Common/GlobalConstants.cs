namespace BeautyBooking.Common
{
    public static class GlobalConstants
    {
        public const string SystemName = "Charley's Nails";

        public const string AdministratorRoleName = "Administrator";

        public const string SalonManagerRoleName = "Manager";

        public const string CloudName = "beauty-booking";

        public static class AccountsSeeding
        {
            public const string Password = "123456";

            public const string AdminEmail = "admin@admin.com";

            public const string SalonManagerEmail = "manager@manager.com";

            public const string UserEmail = "user@user.com";
        }

        public static class DataValidations
        {
            public const int TitleMaxLength = 60;

            public const int TitleMinLength = 5;

            public const int ContentMaxLength = 3500;

            public const int ContentMinLength = 700;

            public const int NameMaxLength = 40;

            public const int NameMinLength = 2;

            public const int DescriptionMaxLength = 700;

            public const int DescriptionMinLength = 50;

            public const int AddressMaxLength = 100;

            public const int AddressMinLength = 5;
        }

        public static class ErrorMessages
        {
            public const string Title = "Title must be between 5 and 60 characters.";

            public const string Content = "Content must be between 700 and 3500 characters.";

            public const string Author = "Author name must be between 2 and 40 characters.";

            public const string Name = "Name must be between 2 and 40 characters.";

            public const string Description = "Description must be between 50 and 700 characters.";

            public const string Address = "Address must be between 5 and 100 characters.";

            public const string Image = "Please select a JPG, JPEG or PNG image smaller than 1MB.";

            public const string DateTime = "Please select a valid DATE and TIME from the datepicker calendar on the left.";

            public const string Rating = "Please choose a valid number of stars from 1 to 5.";
        }

        public static class DateTimeFormats
        {
            public const string DateFormat = "dd-MM-yyyy";

            public const string TimeFormat = "h:mmtt";

            public const string DateTimeFormat = "dd-MM-yyyy h:mmtt";
        }

        public static class Images
        {
            public const string Index = "/Images/index_iyfzwc.jpg";

            public const string CoverBackground = "/Images/cover-bg_nnwh6d.jpg";

            public const string Footer = "/Images/footer_rvuuls.jpg";

            public const string Error404 = "/Images/404_mcjscs.jpg";

            // BlogPosts
            public const string SummerHealthyHair = "/Images/Summer_Essentials_for_Healthy_Hair_lztxwm.jpg";

            public const string MakeUp = "/Images/How_Often_Should_I_Change_My_Make-Up_n4a2mt.jpg";

            public const string SummerBeautyTips = "/Images/Summer_Beauty_Tips_ebdgqa.jpg";

            public const string StressedSkin = "/Images/Saving_Stressed_Skin_xdcjam.jpg";

            // Nail Categories
            public const string Nails = "/Images/Hero/hero1600-gel.jpg";

            public const string Nails1 = "/Images/Hero/hero1600-gelRemoval.jpg";

            public const string Nails2 = "/Images/Hero/hero1600-manicure.jpg";

            public const string Nails3 = "/Images/Hero/hero1600-nailArtSignature.jpg";

            public const string Nails4 = "/Images/Hero/hero1600-nailArtSignature3.jpg";

            public const string Nails5 = "/Images/Hero/hero1600-pedicure.jpg";
        }
        public static class ImagesExtensions {
        public static class SeededDataCounts
        {
            public const int BlogPosts = 4;

            public const int Categories = 6;

            public const int Services = 6;

            public const int Cities = 2;

            public const int Salons = 1;

            public const int Appointments = 0;
        }
        }
    }
}
