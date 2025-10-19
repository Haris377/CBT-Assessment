USE [master]
GO
/****** Object:  Database [KT_APP_DB]    Script Date: 4/15/2025 7:48:46 PM ******/
CREATE DATABASE [KT_APP_DB]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'KT_APP_DB', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.CYKUBE\MSSQL\DATA\KT_APP_DB.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'KT_APP_DB_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.CYKUBE\MSSQL\DATA\KT_APP_DB_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [KT_APP_DB] SET COMPATIBILITY_LEVEL = 160
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [KT_APP_DB].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [KT_APP_DB] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [KT_APP_DB] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [KT_APP_DB] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [KT_APP_DB] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [KT_APP_DB] SET ARITHABORT OFF 
GO
ALTER DATABASE [KT_APP_DB] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [KT_APP_DB] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [KT_APP_DB] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [KT_APP_DB] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [KT_APP_DB] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [KT_APP_DB] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [KT_APP_DB] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [KT_APP_DB] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [KT_APP_DB] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [KT_APP_DB] SET  DISABLE_BROKER 
GO
ALTER DATABASE [KT_APP_DB] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [KT_APP_DB] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [KT_APP_DB] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [KT_APP_DB] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [KT_APP_DB] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [KT_APP_DB] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [KT_APP_DB] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [KT_APP_DB] SET RECOVERY FULL 
GO
ALTER DATABASE [KT_APP_DB] SET  MULTI_USER 
GO
ALTER DATABASE [KT_APP_DB] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [KT_APP_DB] SET DB_CHAINING OFF 
GO
ALTER DATABASE [KT_APP_DB] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [KT_APP_DB] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [KT_APP_DB] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [KT_APP_DB] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
EXEC sys.sp_db_vardecimal_storage_format N'KT_APP_DB', N'ON'
GO
ALTER DATABASE [KT_APP_DB] SET QUERY_STORE = ON
GO
ALTER DATABASE [KT_APP_DB] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [KT_APP_DB]
GO
/****** Object:  Table [dbo].[FinancingCards]    Script Date: 4/15/2025 7:48:46 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FinancingCards](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Title] [nvarchar](200) NOT NULL,
	[Description] [nvarchar](max) NOT NULL,
	[ImageUrl] [nvarchar](500) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PhoneCodes]    Script Date: 4/15/2025 7:48:46 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PhoneCodes](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Country] [nvarchar](100) NOT NULL,
	[Code] [nvarchar](10) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Policies]    Script Date: 4/15/2025 7:48:46 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Policies](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Title] [nvarchar](200) NOT NULL,
	[Description] [nvarchar](max) NOT NULL,
	[CreatedAt] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PrizeOffers]    Script Date: 4/15/2025 7:48:46 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PrizeOffers](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Title] [nvarchar](200) NOT NULL,
	[Description] [nvarchar](max) NOT NULL,
	[ImageUrl] [nvarchar](500) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 4/15/2025 7:48:46 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CustomerName] [nvarchar](255) NOT NULL,
	[ICNumber] [nvarchar](100) NOT NULL,
	[MobileNumber] [nvarchar](50) NOT NULL,
	[Email] [nvarchar](255) NOT NULL,
	[PhoneOtpCode] [nvarchar](10) NULL,
	[EmailOtpCode] [nvarchar](10) NULL,
	[IsPhoneOtpVerified] [bit] NOT NULL,
	[IsEmailOtpVerified] [bit] NOT NULL,
	[IsPolicyAcknowledged] [bit] NOT NULL,
	[EnableBiometric] [bit] NOT NULL,
	[PhoneOtpGeneratedAt] [datetime] NULL,
	[EmailOtpGeneratedAt] [datetime] NULL,
	[Pin] [nvarchar](20) NULL,
	[CreatedAt] [datetime] NULL,
	[IsSignupCompleted] [bit] NOT NULL,
 CONSTRAINT [PK__Users__3214EC07EE82BB96] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[FinancingCards] ON 
GO
INSERT [dbo].[FinancingCards] ([Id], [Title], [Description], [ImageUrl]) VALUES (1, N'Personal Finance', N'Build your home. Together. Realize your dream with our exciting financing with competitive rates.', N'https://example.com/images/personal_finance.jpg')
GO
INSERT [dbo].[FinancingCards] ([Id], [Title], [Description], [ImageUrl]) VALUES (2, N'Auto Finance', N'Drive your dream car today with our easy and flexible auto financing solutions.', N'https://example.com/images/auto_finance.jpg')
GO
INSERT [dbo].[FinancingCards] ([Id], [Title], [Description], [ImageUrl]) VALUES (3, N'Education Finance', N'Invest in your future. Finance your higher education with peace of mind.', N'https://example.com/images/education_finance.jpg')
GO
SET IDENTITY_INSERT [dbo].[FinancingCards] OFF
GO
SET IDENTITY_INSERT [dbo].[PhoneCodes] ON 
GO
INSERT [dbo].[PhoneCodes] ([Id], [Country], [Code]) VALUES (1, N'United States', N'+1')
GO
INSERT [dbo].[PhoneCodes] ([Id], [Country], [Code]) VALUES (2, N'United Kingdom', N'+44')
GO
INSERT [dbo].[PhoneCodes] ([Id], [Country], [Code]) VALUES (3, N'Canada', N'+1')
GO
INSERT [dbo].[PhoneCodes] ([Id], [Country], [Code]) VALUES (4, N'Australia', N'+61')
GO
INSERT [dbo].[PhoneCodes] ([Id], [Country], [Code]) VALUES (5, N'Germany', N'+49')
GO
INSERT [dbo].[PhoneCodes] ([Id], [Country], [Code]) VALUES (6, N'France', N'+33')
GO
INSERT [dbo].[PhoneCodes] ([Id], [Country], [Code]) VALUES (7, N'India', N'+91')
GO
INSERT [dbo].[PhoneCodes] ([Id], [Country], [Code]) VALUES (8, N'Pakistan', N'+92')
GO
INSERT [dbo].[PhoneCodes] ([Id], [Country], [Code]) VALUES (9, N'United Arab Emirates', N'+971')
GO
INSERT [dbo].[PhoneCodes] ([Id], [Country], [Code]) VALUES (10, N'Saudi Arabia', N'+966')
GO
SET IDENTITY_INSERT [dbo].[PhoneCodes] OFF
GO
SET IDENTITY_INSERT [dbo].[Policies] ON 
GO
INSERT [dbo].[Policies] ([Id], [Title], [Description], [CreatedAt]) VALUES (1, N'Privacy Policy', N'This policy describes how we handle your personal data. 

We are committed to protecting your privacy and ensuring that your personal data is handled in a safe and responsible manner. This policy outlines the types of data we collect, how we use it, and your rights regarding your information.

1. Information We Collect:
We collect information such as your name, contact details, location, device information, and usage behavior when you use our services.

2. Purpose of Collection:
The data we collect is used to provide, improve, and personalize our services. It helps us communicate with you, process your requests, and enhance your user experience.

3. Data Sharing:
We do not sell your data. We only share it with trusted partners for service delivery, or when required by law.

4. Security:
We use industry-standard security measures to protect your data from unauthorized access, disclosure, or misuse.

5. Your Rights:
You have the right to access, modify, or delete your data. You can also opt out of marketing communications at any time.

6. Changes to the Policy:
We may update this policy from time to time. Please review it periodically for any changes.

By using our services, you consent to this privacy policy and the data practices it describes.', CAST(N'2025-04-14T23:44:31.787' AS DateTime))
GO
INSERT [dbo].[Policies] ([Id], [Title], [Description], [CreatedAt]) VALUES (2, N'Terms and Conditions', N'These terms govern your use of our services.', CAST(N'2025-04-14T23:44:31.787' AS DateTime))
GO
INSERT [dbo].[Policies] ([Id], [Title], [Description], [CreatedAt]) VALUES (3, N'Refund Policy', N'We offer refunds under the following conditions...', CAST(N'2025-04-14T23:44:31.787' AS DateTime))
GO
INSERT [dbo].[Policies] ([Id], [Title], [Description], [CreatedAt]) VALUES (4, N'Cookie Policy', N'This policy explains how we use cookies on our website.', CAST(N'2025-04-14T23:44:31.787' AS DateTime))
GO
SET IDENTITY_INSERT [dbo].[Policies] OFF
GO
SET IDENTITY_INSERT [dbo].[PrizeOffers] ON 
GO
INSERT [dbo].[PrizeOffers] ([Id], [Title], [Description], [ImageUrl]) VALUES (1, N'Oh my cashback is back!', N'Stand a chance to win cash prize with our financing!', N'https://example.com/images/cashback_offer.jpg')
GO
INSERT [dbo].[PrizeOffers] ([Id], [Title], [Description], [ImageUrl]) VALUES (2, N'Win a trip to Dubai!', N'Apply for any financing product and enter our lucky draw for a luxury trip to Dubai.', N'https://example.com/images/dubai_trip.jpg')
GO
INSERT [dbo].[PrizeOffers] ([Id], [Title], [Description], [ImageUrl]) VALUES (3, N'Double Your Rewards', N'Exclusive limited-time offer to double your reward points.', N'https://example.com/images/double_rewards.jpg')
GO
SET IDENTITY_INSERT [dbo].[PrizeOffers] OFF
GO
ALTER TABLE [dbo].[Policies] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF__Users__IsPhoneOt__37A5467C]  DEFAULT ((0)) FOR [IsPhoneOtpVerified]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF__Users__IsEmailOt__38996AB5]  DEFAULT ((0)) FOR [IsEmailOtpVerified]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF__Users__IsPolicyA__398D8EEE]  DEFAULT ((0)) FOR [IsPolicyAcknowledged]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF__Users__EnableBio__3A81B327]  DEFAULT ((0)) FOR [EnableBiometric]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF_Users_IsSignupComplete]  DEFAULT ((0)) FOR [IsSignupCompleted]
GO
USE [master]
GO
ALTER DATABASE [KT_APP_DB] SET  READ_WRITE 
GO
