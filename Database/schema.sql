USE [EventMgmtRegnDb]
GO
/****** Object:  Table [dbo].[Organizations]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Organizations](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](150) NOT NULL,
	[Email] [nvarchar](200) NOT NULL,
	[Phone] [nvarchar](20) NOT NULL,
	[PasswordHash] [nvarchar](200) NOT NULL,
	[LogoPath] [nvarchar](300) NULL,
	[Description] [nvarchar](1000) NULL,
	[Role] [nvarchar](10) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Organizations_Email] UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Events]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Events](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrganizationId] [int] NOT NULL,
	[Name] [nvarchar](200) NOT NULL,
	[Slug] [nvarchar](220) NOT NULL,
	[Description] [nvarchar](max) NULL,
	[Category] [nvarchar](80) NULL,
	[EventDate] [date] NOT NULL,
	[StartTime] [time](0) NOT NULL,
	[EndTime] [time](0) NOT NULL,
	[Mode] [nvarchar](10) NOT NULL,
	[Venue] [nvarchar](300) NULL,
	[OrganizerName] [nvarchar](150) NULL,
	[ContactEmail] [nvarchar](200) NULL,
	[ContactPhone] [nvarchar](20) NULL,
	[BannerPath] [nvarchar](300) NULL,
	[LogoPath] [nvarchar](300) NULL,
	[Status] [nvarchar](15) NOT NULL,
	[RegistrationClosed] [bit] NOT NULL,
	[RegStartAt] [datetime2](7) NULL,
	[RegEndAt] [datetime2](7) NULL,
	[MaxRegistrations] [int] NOT NULL,
	[IsDeleted] [bit] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[TakedownReason] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Events_Slug] UNIQUE NONCLUSTERED 
(
	[Slug] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Registrations]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Registrations](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EventId] [int] NOT NULL,
	[TicketCategoryId] [int] NOT NULL,
	[RegistrationCode] [char](10) NOT NULL,
	[FullName] [nvarchar](150) NOT NULL,
	[Email] [nvarchar](200) NOT NULL,
	[Phone] [nvarchar](20) NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Reg_Code] UNIQUE NONCLUSTERED 
(
	[RegistrationCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Reg_EventEmail] UNIQUE NONCLUSTERED 
(
	[EventId] ASC,
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[vw_Events]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   VIEW [dbo].[vw_Events] AS
SELECT e.Id, e.OrganizationId, e.Name, e.Slug, e.Description, e.Category,
       e.EventDate, e.StartTime, e.EndTime, e.Mode, e.Venue,
       e.OrganizerName, e.ContactEmail, e.ContactPhone, e.BannerPath, e.LogoPath,
       e.Status, e.RegistrationClosed, e.RegStartAt, e.RegEndAt, e.MaxRegistrations,
       e.CreatedAt, e.TakedownReason, o.IsActive AS OrganizationIsActive,
       (SELECT COUNT(*) FROM Registrations r WHERE r.EventId = e.Id) AS RegistrationCount
FROM Events e
JOIN Organizations o ON o.Id = e.OrganizationId
WHERE e.IsDeleted = 0;
GO
/****** Object:  Table [dbo].[FormFields]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FormFields](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EventId] [int] NOT NULL,
	[SystemKey] [nvarchar](20) NULL,
	[Label] [nvarchar](150) NOT NULL,
	[FieldType] [nvarchar](15) NOT NULL,
	[IsRequired] [bit] NOT NULL,
	[OptionsJson] [nvarchar](max) NULL,
	[MinLength] [int] NULL,
	[MaxLength] [int] NULL,
	[MinValue] [decimal](18, 2) NULL,
	[MaxValue] [decimal](18, 2) NULL,
	[SortOrder] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_FormFields_Label] UNIQUE NONCLUSTERED 
(
	[EventId] ASC,
	[Label] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LandingPages]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LandingPages](
	[EventId] [int] NOT NULL,
	[Template] [nvarchar](20) NOT NULL,
	[HeadingText] [nvarchar](250) NULL,
	[Tagline] [nvarchar](400) NULL,
	[PrimaryColor] [char](7) NOT NULL,
	[BackgroundColor] [char](7) NOT NULL,
	[FontFamily] [nvarchar](60) NOT NULL,
	[HeroImagePath] [nvarchar](300) NULL,
	[UpdatedAt] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[EventId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PageSections]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PageSections](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EventId] [int] NOT NULL,
	[SectionType] [nvarchar](20) NOT NULL,
	[Title] [nvarchar](200) NOT NULL,
	[Body] [nvarchar](max) NULL,
	[ItemsJson] [nvarchar](max) NULL,
	[ImagePath] [nvarchar](300) NULL,
	[SortOrder] [int] NOT NULL,
	[IsVisible] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RegistrationAnswers]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RegistrationAnswers](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RegistrationId] [int] NOT NULL,
	[FormFieldId] [int] NULL,
	[FieldLabel] [nvarchar](150) NOT NULL,
	[Value] [nvarchar](max) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TicketCategories]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TicketCategories](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EventId] [int] NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
	[Quantity] [int] NOT NULL,
	[SortOrder] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Tickets_EventName] UNIQUE NONCLUSTERED 
(
	[EventId] ASC,
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Events] ADD  DEFAULT ('Draft') FOR [Status]
GO
ALTER TABLE [dbo].[Events] ADD  DEFAULT ((0)) FOR [RegistrationClosed]
GO
ALTER TABLE [dbo].[Events] ADD  DEFAULT ((0)) FOR [MaxRegistrations]
GO
ALTER TABLE [dbo].[Events] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[Events] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[FormFields] ADD  DEFAULT ((0)) FOR [IsRequired]
GO
ALTER TABLE [dbo].[LandingPages] ADD  DEFAULT ('classic') FOR [Template]
GO
ALTER TABLE [dbo].[LandingPages] ADD  DEFAULT ('#4f46e5') FOR [PrimaryColor]
GO
ALTER TABLE [dbo].[LandingPages] ADD  DEFAULT ('#ffffff') FOR [BackgroundColor]
GO
ALTER TABLE [dbo].[LandingPages] ADD  DEFAULT ('Inter') FOR [FontFamily]
GO
ALTER TABLE [dbo].[LandingPages] ADD  DEFAULT (sysutcdatetime()) FOR [UpdatedAt]
GO
ALTER TABLE [dbo].[Organizations] ADD  DEFAULT ('Org') FOR [Role]
GO
ALTER TABLE [dbo].[Organizations] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Organizations] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[PageSections] ADD  DEFAULT ((1)) FOR [IsVisible]
GO
ALTER TABLE [dbo].[Registrations] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[TicketCategories] ADD  DEFAULT ((0)) FOR [SortOrder]
GO
ALTER TABLE [dbo].[Events]  WITH CHECK ADD  CONSTRAINT [FK_Events_Organizations] FOREIGN KEY([OrganizationId])
REFERENCES [dbo].[Organizations] ([Id])
GO
ALTER TABLE [dbo].[Events] CHECK CONSTRAINT [FK_Events_Organizations]
GO
ALTER TABLE [dbo].[FormFields]  WITH CHECK ADD  CONSTRAINT [FK_FormFields_Events] FOREIGN KEY([EventId])
REFERENCES [dbo].[Events] ([Id])
GO
ALTER TABLE [dbo].[FormFields] CHECK CONSTRAINT [FK_FormFields_Events]
GO
ALTER TABLE [dbo].[LandingPages]  WITH CHECK ADD  CONSTRAINT [FK_LandingPages_Events] FOREIGN KEY([EventId])
REFERENCES [dbo].[Events] ([Id])
GO
ALTER TABLE [dbo].[LandingPages] CHECK CONSTRAINT [FK_LandingPages_Events]
GO
ALTER TABLE [dbo].[PageSections]  WITH CHECK ADD  CONSTRAINT [FK_PageSections_Events] FOREIGN KEY([EventId])
REFERENCES [dbo].[Events] ([Id])
GO
ALTER TABLE [dbo].[PageSections] CHECK CONSTRAINT [FK_PageSections_Events]
GO
ALTER TABLE [dbo].[RegistrationAnswers]  WITH CHECK ADD  CONSTRAINT [FK_RegAnswers_FormFields] FOREIGN KEY([FormFieldId])
REFERENCES [dbo].[FormFields] ([Id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[RegistrationAnswers] CHECK CONSTRAINT [FK_RegAnswers_FormFields]
GO
ALTER TABLE [dbo].[RegistrationAnswers]  WITH CHECK ADD  CONSTRAINT [FK_RegAnswers_Registrations] FOREIGN KEY([RegistrationId])
REFERENCES [dbo].[Registrations] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[RegistrationAnswers] CHECK CONSTRAINT [FK_RegAnswers_Registrations]
GO
ALTER TABLE [dbo].[Registrations]  WITH CHECK ADD  CONSTRAINT [FK_Reg_Events] FOREIGN KEY([EventId])
REFERENCES [dbo].[Events] ([Id])
GO
ALTER TABLE [dbo].[Registrations] CHECK CONSTRAINT [FK_Reg_Events]
GO
ALTER TABLE [dbo].[Registrations]  WITH CHECK ADD  CONSTRAINT [FK_Reg_Tickets] FOREIGN KEY([TicketCategoryId])
REFERENCES [dbo].[TicketCategories] ([Id])
GO
ALTER TABLE [dbo].[Registrations] CHECK CONSTRAINT [FK_Reg_Tickets]
GO
ALTER TABLE [dbo].[TicketCategories]  WITH CHECK ADD  CONSTRAINT [FK_Tickets_Events] FOREIGN KEY([EventId])
REFERENCES [dbo].[Events] ([Id])
GO
ALTER TABLE [dbo].[TicketCategories] CHECK CONSTRAINT [FK_Tickets_Events]
GO
ALTER TABLE [dbo].[Events]  WITH CHECK ADD  CONSTRAINT [CK_Events_Mode] CHECK  (([Mode]='Offline' OR [Mode]='Online'))
GO
ALTER TABLE [dbo].[Events] CHECK CONSTRAINT [CK_Events_Mode]
GO
ALTER TABLE [dbo].[Events]  WITH CHECK ADD  CONSTRAINT [CK_Events_Status] CHECK  (([Status]='TakenDown' OR [Status]='Cancelled' OR [Status]='Unpublished' OR [Status]='Published' OR [Status]='Draft'))
GO
ALTER TABLE [dbo].[Events] CHECK CONSTRAINT [CK_Events_Status]
GO
ALTER TABLE [dbo].[FormFields]  WITH CHECK ADD  CONSTRAINT [CK_FormFields_SystemKey] CHECK  (([SystemKey] IS NULL OR ([SystemKey]='Phone' OR [SystemKey]='Email' OR [SystemKey]='FullName')))
GO
ALTER TABLE [dbo].[FormFields] CHECK CONSTRAINT [CK_FormFields_SystemKey]
GO
ALTER TABLE [dbo].[FormFields]  WITH CHECK ADD  CONSTRAINT [CK_FormFields_Type] CHECK  (([FieldType]='date' OR [FieldType]='checkbox' OR [FieldType]='radio' OR [FieldType]='dropdown' OR [FieldType]='number' OR [FieldType]='phone' OR [FieldType]='email' OR [FieldType]='textarea' OR [FieldType]='text'))
GO
ALTER TABLE [dbo].[FormFields] CHECK CONSTRAINT [CK_FormFields_Type]
GO
ALTER TABLE [dbo].[PageSections]  WITH CHECK ADD  CONSTRAINT [CK_PageSections_Type] CHECK  (([SectionType]='Contact' OR [SectionType]='FAQ' OR [SectionType]='Venue' OR [SectionType]='Sponsors' OR [SectionType]='Speakers' OR [SectionType]='Schedule' OR [SectionType]='Highlights' OR [SectionType]='About'))
GO
ALTER TABLE [dbo].[PageSections] CHECK CONSTRAINT [CK_PageSections_Type]
GO
ALTER TABLE [dbo].[TicketCategories]  WITH CHECK ADD  CONSTRAINT [CK_Tickets_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[TicketCategories] CHECK CONSTRAINT [CK_Tickets_Quantity]
GO
/****** Object:  StoredProcedure [dbo].[sp_Admin]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

----------------------------
CREATE   PROCEDURE [dbo].[sp_Admin]
    @Action         NVARCHAR(30),
    @Id             INT           = NULL,
    @Name           NVARCHAR(150) = NULL,
    @Email          NVARCHAR(200) = NULL,
    @Phone          NVARCHAR(20)  = NULL,
    @PasswordHash   NVARCHAR(200) = NULL,
    @Search         NVARCHAR(400) = NULL,   -- LIKE ke special characters app me escape hokar aate hain
    @Active         BIT           = NULL,
    @Status         NVARCHAR(15)  = NULL,
    @OrganizationId INT           = NULL,
    @Reason         NVARCHAR(500) = NULL,
    @PageNumber     INT           = 1,
    @PageSize       INT           = 20
AS
BEGIN
    SET NOCOUNT ON;

    -- ===== Admin login aur pehla admin =====

    -- Sirf Role = 'Admin' wale account
    IF @Action = 'GET_ADMIN_BY_EMAIL'
    BEGIN
        SELECT Id, Name, Email, PasswordHash, IsActive
        FROM Organizations
        WHERE Email = @Email AND Role = 'Admin';
        RETURN;
    END

    -- Result: > 0 naya admin | 0 admin pehle se hai | -1 ye email kisi organization ka hai
    IF @Action = 'SEED_ADMIN'
    BEGIN
        IF EXISTS (SELECT 1 FROM Organizations WHERE Role = 'Admin') BEGIN SELECT 0; RETURN; END
        IF EXISTS (SELECT 1 FROM Organizations WHERE Email = @Email) BEGIN SELECT -1; RETURN; END

        INSERT INTO Organizations (Name, Email, Phone, PasswordHash, Role)
        VALUES (@Name, @Email, @Phone, @PasswordHash, 'Admin');
        SELECT CAST(SCOPE_IDENTITY() AS INT);
        RETURN;
    END

    -- ===== Platform stats =====

    IF @Action = 'PLATFORM_STATS'
    BEGIN
        SELECT
            (SELECT COUNT(*) FROM Organizations WHERE Role = 'Org')                     AS TotalOrganizations,
            (SELECT COUNT(*) FROM Organizations WHERE Role = 'Org' AND IsActive = 1)    AS ActiveOrganizations,
            (SELECT COUNT(*) FROM Events WHERE IsDeleted = 0)                           AS TotalEvents,
            (SELECT COUNT(*) FROM Events WHERE IsDeleted = 0 AND Status = 'Published')  AS PublishedEvents,
            (SELECT COUNT(*) FROM Events WHERE IsDeleted = 0 AND Status = 'TakenDown')  AS TakenDownEvents,
            (SELECT COUNT(*) FROM Registrations)                                        AS TotalRegistrations;
        RETURN;
    END

    -- ===== Organizations =====

    IF @Action = 'ORG_COUNT'
    BEGIN
        SELECT COUNT(*)
        FROM Organizations o
        WHERE o.Role = 'Org'
          AND (@Active IS NULL OR o.IsActive = @Active)
          AND (@Search IS NULL OR o.Name LIKE '%' + @Search + '%' OR o.Email LIKE '%' + @Search + '%');
        RETURN;
    END

    IF @Action = 'ORG_SEARCH'
    BEGIN
        SELECT o.Id, o.Name, o.Email, o.Phone, o.IsActive, o.CreatedAt,
               (SELECT COUNT(*) FROM Events e WHERE e.OrganizationId = o.Id AND e.IsDeleted = 0) AS EventCount,
               (SELECT COUNT(*) FROM Registrations r JOIN Events e ON e.Id = r.EventId
                 WHERE e.OrganizationId = o.Id) AS RegistrationCount
        FROM Organizations o
        WHERE o.Role = 'Org'
          AND (@Active IS NULL OR o.IsActive = @Active)
          AND (@Search IS NULL OR o.Name LIKE '%' + @Search + '%' OR o.Email LIKE '%' + @Search + '%')
        ORDER BY o.CreatedAt DESC, o.Id DESC
        OFFSET (@PageNumber - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
        RETURN;
    END

    -- Admin account khud ko deactivate na kar sake, isliye Role = 'Org'
    IF @Action = 'ORG_SET_ACTIVE'
    BEGIN
        UPDATE Organizations SET IsActive = @Active WHERE Id = @Id AND Role = 'Org';
        SELECT @@ROWCOUNT;
        RETURN;
    END

    -- ===== Events (saare organizations ke) =====

    IF @Action = 'EVENT_COUNT'
    BEGIN
        SELECT COUNT(*)
        FROM Events e
        JOIN Organizations o ON o.Id = e.OrganizationId
        WHERE e.IsDeleted = 0
          AND (@Status IS NULL OR e.Status = @Status)
          AND (@OrganizationId IS NULL OR e.OrganizationId = @OrganizationId)
          AND (@Search IS NULL OR e.Name LIKE '%' + @Search + '%'
                               OR e.Slug LIKE '%' + @Search + '%'
                               OR o.Name LIKE '%' + @Search + '%');
        RETURN;
    END

    IF @Action = 'EVENT_SEARCH'
    BEGIN
        SELECT e.Id, e.Name, e.Slug, e.EventDate, e.Status, e.TakedownReason, e.CreatedAt,
               e.OrganizationId, o.Name AS OrganizationName, o.IsActive AS OrganizationIsActive,
               (SELECT COUNT(*) FROM Registrations r WHERE r.EventId = e.Id) AS RegistrationCount
        FROM Events e
        JOIN Organizations o ON o.Id = e.OrganizationId
        WHERE e.IsDeleted = 0
          AND (@Status IS NULL OR e.Status = @Status)
          AND (@OrganizationId IS NULL OR e.OrganizationId = @OrganizationId)
          AND (@Search IS NULL OR e.Name LIKE '%' + @Search + '%'
                               OR e.Slug LIKE '%' + @Search + '%'
                               OR o.Name LIKE '%' + @Search + '%')
        ORDER BY e.CreatedAt DESC, e.Id DESC
        OFFSET (@PageNumber - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
        RETURN;
    END

    IF @Action = 'EVENT_GET'
    BEGIN
        SELECT e.Id, e.Name, e.Slug, e.EventDate, e.Status, e.TakedownReason, e.CreatedAt,
               e.OrganizationId, o.Name AS OrganizationName, o.IsActive AS OrganizationIsActive,
               (SELECT COUNT(*) FROM Registrations r WHERE r.EventId = e.Id) AS RegistrationCount
        FROM Events e
        JOIN Organizations o ON o.Id = e.OrganizationId
        WHERE e.Id = @Id AND e.IsDeleted = 0;
        RETURN;
    END

    -- Take down: status TakenDown, public page band, organizer dobara publish nahi kar sakta
    IF @Action = 'EVENT_TAKEDOWN'
    BEGIN
        UPDATE Events SET Status = 'TakenDown', TakedownReason = @Reason
        WHERE Id = @Id AND IsDeleted = 0 AND Status <> 'TakenDown';
        SELECT @@ROWCOUNT;
        RETURN;
    END

    -- Restore: Unpublished par wapas, organizer khud dobara publish karega
    IF @Action = 'EVENT_RESTORE'
    BEGIN
        UPDATE Events SET Status = 'Unpublished', TakedownReason = NULL
        WHERE Id = @Id AND IsDeleted = 0 AND Status = 'TakenDown';
        SELECT @@ROWCOUNT;
        RETURN;
    END

    ;THROW 50000, 'Invalid @Action for sp_Admin', 1;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Event]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Event]
    @Action             NVARCHAR(30),
    @Id                 INT            = NULL,
    @OrganizationId     INT            = NULL,
    @Name               NVARCHAR(200)  = NULL,
    @Slug               NVARCHAR(220)  = NULL,
    @Description        NVARCHAR(MAX)  = NULL,
    @Category           NVARCHAR(80)   = NULL,
    @EventDate          DATE           = NULL,
    @StartTime          TIME(0)        = NULL,
    @EndTime            TIME(0)        = NULL,
    @Mode               NVARCHAR(10)   = NULL,
    @Venue              NVARCHAR(300)  = NULL,
    @OrganizerName      NVARCHAR(150)  = NULL,
    @ContactEmail       NVARCHAR(200)  = NULL,
    @ContactPhone       NVARCHAR(20)   = NULL,
    @BannerPath         NVARCHAR(300)  = NULL,
    @LogoPath           NVARCHAR(300)  = NULL,
    @Top                INT            = 5,
    @RegStartAt         DATETIME2      = NULL,
    @RegEndAt           DATETIME2      = NULL,
    @MaxRegistrations   INT            = NULL,
    @Status             NVARCHAR(15)   = NULL,
    @RegistrationClosed BIT            = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Today DATE = CAST(GETDATE() AS DATE);

    IF @Action = 'CREATE'
    BEGIN
        IF EXISTS (SELECT 1 FROM Events WHERE Slug = @Slug)
        BEGIN SELECT -1; RETURN; END

        INSERT INTO Events (OrganizationId, Name, Slug, Description, Category, EventDate, StartTime, EndTime,
                            Mode, Venue, OrganizerName, ContactEmail, ContactPhone, BannerPath, LogoPath)
        VALUES (@OrganizationId, @Name, @Slug, @Description, @Category, @EventDate, @StartTime, @EndTime,
                @Mode, @Venue, @OrganizerName, @ContactEmail, @ContactPhone, @BannerPath, @LogoPath);

        SELECT CAST(SCOPE_IDENTITY() AS INT);
        RETURN;
    END

    IF @Action = 'UPDATE'
    BEGIN
        UPDATE Events
        SET Name = @Name, Description = @Description, Category = @Category,
            EventDate = @EventDate, StartTime = @StartTime, EndTime = @EndTime,
            Mode = @Mode, Venue = @Venue, OrganizerName = @OrganizerName,
            ContactEmail = @ContactEmail, ContactPhone = @ContactPhone,
            BannerPath = @BannerPath, LogoPath = @LogoPath
        WHERE Id = @Id AND OrganizationId = @OrganizationId AND IsDeleted = 0;

        SELECT @@ROWCOUNT;
        RETURN;
    END

    IF @Action = 'UPDATE_REG_SETTINGS'
    BEGIN
        UPDATE Events
        SET RegStartAt = @RegStartAt, RegEndAt = @RegEndAt, MaxRegistrations = @MaxRegistrations
        WHERE Id = @Id AND OrganizationId = @OrganizationId AND IsDeleted = 0;

        SELECT @@ROWCOUNT;
        RETURN;
    END

    -- Naya: Draft / Published / Unpublished / Cancelled (CHECK constraint galat value rok deta hai)
    IF @Action = 'SET_STATUS'
    BEGIN
        UPDATE Events SET Status = @Status
        WHERE Id = @Id AND OrganizationId = @OrganizationId AND IsDeleted = 0;

        SELECT @@ROWCOUNT;
        RETURN;
    END

    -- Naya: registrations band ya dobara shuru
    IF @Action = 'SET_REGISTRATION_CLOSED'
    BEGIN
        UPDATE Events SET RegistrationClosed = @RegistrationClosed
        WHERE Id = @Id AND OrganizationId = @OrganizationId AND IsDeleted = 0;

        SELECT @@ROWCOUNT;
        RETURN;
    END

    -- Naya (Step 8 me use hoga): soft delete, row rehti hai par dikhti nahi
    IF @Action = 'DELETE'
    BEGIN
        UPDATE Events
        SET IsDeleted = 1,
            Status = CASE WHEN Status = 'Published' THEN 'Unpublished' ELSE Status END
        WHERE Id = @Id AND OrganizationId = @OrganizationId AND IsDeleted = 0;

        SELECT @@ROWCOUNT;
        RETURN;
    END

    IF @Action = 'GET_BY_ID'
    BEGIN
        SELECT * FROM vw_Events WHERE Id = @Id AND OrganizationId = @OrganizationId;
        RETURN;
    END

    -- Naya: public page ke liye, organization ki pehchaan nahi, sirf Published
    IF @Action = 'GET_PUBLIC_BY_SLUG'
    BEGIN
        SELECT * FROM vw_Events WHERE Slug = @Slug AND Status = 'Published';
        RETURN;
    END

    IF @Action = 'GET_BY_ORG'
    BEGIN
        SELECT * FROM vw_Events WHERE OrganizationId = @OrganizationId
        ORDER BY EventDate DESC, Id DESC;
        RETURN;
    END

    IF @Action = 'GET_UPCOMING'
    BEGIN
        SELECT TOP (@Top) * FROM vw_Events
        WHERE OrganizationId = @OrganizationId AND EventDate >= @Today
        ORDER BY EventDate, StartTime;
        RETURN;
    END

    IF @Action = 'GET_PAST'
    BEGIN
        SELECT TOP (@Top) * FROM vw_Events
        WHERE OrganizationId = @OrganizationId AND EventDate < @Today
        ORDER BY EventDate DESC;
        RETURN;
    END

    IF @Action = 'SLUG_EXISTS'
    BEGIN
        SELECT CASE WHEN EXISTS (SELECT 1 FROM Events WHERE Slug = @Slug) THEN 1 ELSE 0 END;
        RETURN;
    END

    IF @Action = 'DASHBOARD_STATS'
    BEGIN
        SELECT
            (SELECT COUNT(*) FROM Events
              WHERE OrganizationId = @OrganizationId AND IsDeleted = 0) AS TotalEvents,
            (SELECT COUNT(*) FROM Events
              WHERE OrganizationId = @OrganizationId AND IsDeleted = 0
                AND Status = 'Published' AND EventDate >= @Today) AS ActiveEvents,
            (SELECT COUNT(*) FROM Registrations r
              JOIN Events e ON e.Id = r.EventId
              WHERE e.OrganizationId = @OrganizationId AND e.IsDeleted = 0) AS TotalRegistrations;
        RETURN;
    END

    ;THROW 50000, 'Invalid @Action for sp_Event', 1;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_FormField]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_FormField]
    @Action      NVARCHAR(30),
    @Id          INT           = NULL,
    @EventId     INT           = NULL,
    @SystemKey   NVARCHAR(20)  = NULL,
    @Label       NVARCHAR(150) = NULL,
    @FieldType   NVARCHAR(15)  = NULL,
    @IsRequired  BIT           = NULL,
    @OptionsJson NVARCHAR(MAX) = NULL,
    @MinLength   INT           = NULL,
    @MaxLength   INT           = NULL,
    @MinValue    DECIMAL(18,2) = NULL,
    @MaxValue    DECIMAL(18,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CurSort INT, @OtherId INT, @OtherSort INT;

    IF @Action = 'GET_BY_EVENT'
    BEGIN
        SELECT Id, EventId, SystemKey, Label, FieldType, IsRequired, OptionsJson,
               MinLength, MaxLength, MinValue, MaxValue, SortOrder
        FROM FormFields WHERE EventId = @EventId ORDER BY SortOrder;
        RETURN;
    END

    -- Event ka form khaali ho to Full Name, Email, Phone daal do (dobara chalane par kuch nahi hota)
    IF @Action = 'SEED_DEFAULTS'
    BEGIN
        BEGIN TRY
            IF NOT EXISTS (SELECT 1 FROM FormFields WHERE EventId = @EventId)
                INSERT INTO FormFields (EventId, SystemKey, Label, FieldType, IsRequired, SortOrder)
                VALUES (@EventId, 'FullName', 'Full Name', 'text',  1, 1),
                       (@EventId, 'Email',    'Email',     'email', 1, 2),
                       (@EventId, 'Phone',    'Phone',     'phone', 1, 3);
        END TRY
        BEGIN CATCH
            -- Do requests ek saath seed karein to doosri ko unique index error aayega, ignore karo
        END CATCH
        SELECT 1;
        RETURN;
    END

    IF @Action = 'ADD'
    BEGIN
        INSERT INTO FormFields (EventId, SystemKey, Label, FieldType, IsRequired, OptionsJson,
                                MinLength, MaxLength, MinValue, MaxValue, SortOrder)
        VALUES (@EventId, @SystemKey, @Label, @FieldType, @IsRequired, @OptionsJson,
                @MinLength, @MaxLength, @MinValue, @MaxValue,
                ISNULL((SELECT MAX(SortOrder) FROM FormFields WHERE EventId = @EventId), 0) + 1);
        SELECT CAST(SCOPE_IDENTITY() AS INT);
        RETURN;
    END

    -- Full Name aur Email ko SQL level par bhi badalne/hatane se roka gaya hai
    IF @Action = 'UPDATE'
    BEGIN
        UPDATE FormFields
        SET Label = @Label, FieldType = @FieldType, IsRequired = @IsRequired, OptionsJson = @OptionsJson,
            MinLength = @MinLength, MaxLength = @MaxLength, MinValue = @MinValue, MaxValue = @MaxValue
        WHERE Id = @Id AND EventId = @EventId AND (SystemKey IS NULL OR SystemKey = 'Phone');
        SELECT @@ROWCOUNT;
        RETURN;
    END

    IF @Action = 'DELETE'
    BEGIN
        DELETE FROM FormFields
        WHERE Id = @Id AND EventId = @EventId AND (SystemKey IS NULL OR SystemKey = 'Phone');
        SELECT @@ROWCOUNT;
        RETURN;
    END

    IF @Action IN ('MOVE_UP', 'MOVE_DOWN')
    BEGIN
        SELECT @CurSort = SortOrder FROM FormFields WHERE Id = @Id AND EventId = @EventId;
        IF @CurSort IS NULL BEGIN SELECT 0; RETURN; END

        IF @Action = 'MOVE_UP'
            SELECT TOP 1 @OtherId = Id, @OtherSort = SortOrder FROM FormFields
            WHERE EventId = @EventId AND SortOrder < @CurSort ORDER BY SortOrder DESC;
        ELSE
            SELECT TOP 1 @OtherId = Id, @OtherSort = SortOrder FROM FormFields
            WHERE EventId = @EventId AND SortOrder > @CurSort ORDER BY SortOrder ASC;

        IF @OtherId IS NULL BEGIN SELECT 0; RETURN; END

        BEGIN TRAN;
        UPDATE FormFields SET SortOrder = @OtherSort WHERE Id = @Id;
        UPDATE FormFields SET SortOrder = @CurSort   WHERE Id = @OtherId;
        COMMIT;
        SELECT 1;
        RETURN;
    END

    ;THROW 50000, 'Invalid @Action for sp_FormField', 1;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_LandingPage]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_LandingPage]
    @Action          NVARCHAR(30),
    @EventId         INT           = NULL,
    @Template        NVARCHAR(20)  = NULL,
    @HeadingText     NVARCHAR(250) = NULL,
    @Tagline         NVARCHAR(400) = NULL,
    @PrimaryColor    CHAR(7)       = NULL,
    @BackgroundColor CHAR(7)       = NULL,
    @FontFamily      NVARCHAR(60)  = NULL,
    @HeroImagePath   NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Action = 'GET'
    BEGIN
        SELECT EventId, Template, HeadingText, Tagline, PrimaryColor, BackgroundColor, FontFamily, HeroImagePath
        FROM   LandingPages WHERE EventId = @EventId;
        RETURN;
    END

    -- Row ho to update, nahi to insert
    IF @Action = 'SAVE'
    BEGIN
        IF EXISTS (SELECT 1 FROM LandingPages WHERE EventId = @EventId)
            UPDATE LandingPages
            SET Template = @Template, HeadingText = @HeadingText, Tagline = @Tagline,
                PrimaryColor = @PrimaryColor, BackgroundColor = @BackgroundColor,
                FontFamily = @FontFamily, HeroImagePath = @HeroImagePath,
                UpdatedAt = SYSUTCDATETIME()
            WHERE EventId = @EventId;
        ELSE
            INSERT INTO LandingPages (EventId, Template, HeadingText, Tagline, PrimaryColor, BackgroundColor, FontFamily, HeroImagePath)
            VALUES (@EventId, @Template, @HeadingText, @Tagline, @PrimaryColor, @BackgroundColor, @FontFamily, @HeroImagePath);

        SELECT 1;
        RETURN;
    END

    ;THROW 50000, 'Invalid @Action for sp_LandingPage', 1;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Organization]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Organization]
    @Action       NVARCHAR(30),
    @Id           INT            = NULL,
    @Name         NVARCHAR(150)  = NULL,
    @Email        NVARCHAR(200)  = NULL,
    @Phone        NVARCHAR(20)   = NULL,
    @PasswordHash NVARCHAR(200)  = NULL,
    @LogoPath     NVARCHAR(300)  = NULL,
    @Description  NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Naya organization: naya Id deta hai, ya -1 agar email pehle se hai
    IF @Action = 'REGISTER'
    BEGIN
        IF EXISTS (SELECT 1 FROM Organizations WHERE Email = @Email)
        BEGIN
            SELECT -1;
            RETURN;
        END

        INSERT INTO Organizations (Name, Email, Phone, PasswordHash, LogoPath, Description)
        VALUES (@Name, @Email, @Phone, @PasswordHash, @LogoPath, @Description);

        SELECT CAST(SCOPE_IDENTITY() AS INT);
        RETURN;
    END

    -- Email registered hai ya nahi: 1 ya 0
    IF @Action = 'EMAIL_EXISTS'
    BEGIN
        SELECT CASE WHEN EXISTS (SELECT 1 FROM Organizations WHERE Email = @Email)
                    THEN 1 ELSE 0 END;
        RETURN;
    END

    IF @Action = 'GET_BY_EMAIL'
    BEGIN
        SELECT Id, Name, Email, Phone, PasswordHash, LogoPath, Description, Role, IsActive, CreatedAt
        FROM Organizations
        WHERE Email = @Email;
        RETURN;
    END

    IF @Action = 'GET_BY_ID'
    BEGIN
        SELECT Id, Name, Email, Phone, PasswordHash, LogoPath, Description, Role, IsActive, CreatedAt
        FROM Organizations
        WHERE Id = @Id;
        RETURN;
    END

    -- Galat action naam likha ho to chupchap fail na ho, error de
    --THROW 50000, 'Invalid @Action for sp_Organization', 1;
END
--GO
GO
/****** Object:  StoredProcedure [dbo].[sp_PageSection]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_PageSection]
    @Action      NVARCHAR(30),
    @Id          INT           = NULL,
    @EventId     INT           = NULL,
    @SectionType NVARCHAR(20)  = NULL,
    @Title       NVARCHAR(200) = NULL,
    @Body        NVARCHAR(MAX) = NULL,
    @ItemsJson   NVARCHAR(MAX) = NULL,
    @ImagePath   NVARCHAR(300) = NULL,
    @IsVisible   BIT           = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CurSort INT, @OtherId INT, @OtherSort INT;

    IF @Action = 'GET_BY_EVENT'
    BEGIN
        SELECT Id, EventId, SectionType, Title, Body, ItemsJson, ImagePath, SortOrder, IsVisible
        FROM PageSections WHERE EventId = @EventId ORDER BY SortOrder;
        RETURN;
    END

    -- Section ka Id hamesha EventId ke saath check hota hai
    IF @Action = 'GET_BY_ID'
    BEGIN
        SELECT Id, EventId, SectionType, Title, Body, ItemsJson, ImagePath, SortOrder, IsVisible
        FROM PageSections WHERE Id = @Id AND EventId = @EventId;
        RETURN;
    END

    -- Naya section sabse neeche judta hai
    IF @Action = 'ADD'
    BEGIN
        INSERT INTO PageSections (EventId, SectionType, Title, Body, ItemsJson, ImagePath, SortOrder)
        VALUES (@EventId, @SectionType, @Title, @Body, @ItemsJson, @ImagePath,
                ISNULL((SELECT MAX(SortOrder) FROM PageSections WHERE EventId = @EventId), 0) + 1);
        SELECT CAST(SCOPE_IDENTITY() AS INT);
        RETURN;
    END

    IF @Action = 'UPDATE'
    BEGIN
        UPDATE PageSections
        SET Title = @Title, Body = @Body, ItemsJson = @ItemsJson,
            ImagePath = @ImagePath, IsVisible = @IsVisible
        WHERE Id = @Id AND EventId = @EventId;
        SELECT @@ROWCOUNT;
        RETURN;
    END

    IF @Action = 'DELETE'
    BEGIN
        DELETE FROM PageSections WHERE Id = @Id AND EventId = @EventId;
        SELECT @@ROWCOUNT;
        RETURN;
    END

    IF @Action = 'TOGGLE_VISIBLE'
    BEGIN
        UPDATE PageSections
        SET IsVisible = CASE WHEN IsVisible = 1 THEN 0 ELSE 1 END
        WHERE Id = @Id AND EventId = @EventId;
        SELECT @@ROWCOUNT;
        RETURN;
    END

    -- Upar/neeche: pados wale section ke saath SortOrder badal lo
    IF @Action IN ('MOVE_UP', 'MOVE_DOWN')
    BEGIN
        SELECT @CurSort = SortOrder FROM PageSections WHERE Id = @Id AND EventId = @EventId;
        IF @CurSort IS NULL BEGIN SELECT 0; RETURN; END

        IF @Action = 'MOVE_UP'
            SELECT TOP 1 @OtherId = Id, @OtherSort = SortOrder FROM PageSections
            WHERE EventId = @EventId AND SortOrder < @CurSort ORDER BY SortOrder DESC;
        ELSE
            SELECT TOP 1 @OtherId = Id, @OtherSort = SortOrder FROM PageSections
            WHERE EventId = @EventId AND SortOrder > @CurSort ORDER BY SortOrder ASC;

        IF @OtherId IS NULL BEGIN SELECT 0; RETURN; END   -- pehle/aakhri section ko aur nahi hila sakte

        BEGIN TRAN;
        UPDATE PageSections SET SortOrder = @OtherSort WHERE Id = @Id;
        UPDATE PageSections SET SortOrder = @CurSort   WHERE Id = @OtherId;
        COMMIT;
        SELECT 1;
        RETURN;
    END

    ;THROW 50000, 'Invalid @Action for sp_PageSection', 1;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Registration]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Registration]
    @Action           NVARCHAR(30),
    @Id               INT           = NULL,
    @OrganizationId   INT           = NULL,
    @Top              INT           = 10,
    @EventId          INT           = NULL,
    @TicketCategoryId INT           = NULL,
    @RegistrationCode CHAR(10)      = NULL,
    @FullName         NVARCHAR(150) = NULL,
    @Email            NVARCHAR(200) = NULL,
    @Phone            NVARCHAR(20)  = NULL,
    @AnswersJson      NVARCHAR(MAX) = NULL,
    @Now              DATETIME2     = NULL,
    @Search           NVARCHAR(400) = NULL,   -- LIKE ke special characters app me escape hokar aate hain
    @FromUtc          DATETIME2     = NULL,
    @ToUtc            DATETIME2     = NULL,   -- is time se pehle tak (exclusive)
    @PageNumber       INT           = 1,
    @PageSize         INT           = 20,
    @OffsetMinutes    INT           = 330
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @Action = 'GET_RECENT_BY_ORG'
    BEGIN
        SELECT TOP (@Top) r.Id, r.RegistrationCode, r.FullName, r.Email, r.CreatedAt,
               e.Id AS EventId, e.Name AS EventName, t.Name AS TicketName
        FROM Registrations r
        JOIN Events e           ON e.Id = r.EventId
        JOIN TicketCategories t ON t.Id = r.TicketCategoryId
        WHERE e.OrganizationId = @OrganizationId AND e.IsDeleted = 0
        ORDER BY r.CreatedAt DESC;
        RETURN;
    END

    IF @Action = 'GET_BY_CODE'
    BEGIN
        SELECT r.Id, r.RegistrationCode, r.FullName, r.Email, r.Phone, r.CreatedAt,
               e.Id AS EventId, e.Name AS EventName, e.Slug, e.EventDate, e.StartTime, e.EndTime,
               e.Mode, e.Venue, e.OrganizerName, e.ContactEmail, e.ContactPhone,
               t.Name AS TicketName
        FROM Registrations r
        JOIN Events e           ON e.Id = r.EventId
        JOIN TicketCategories t ON t.Id = r.TicketCategoryId
        WHERE r.RegistrationCode = @RegistrationCode;
        RETURN;
    END

    -- Result: > 0 naya Id | -1 khuli nahi | -2 event full | -3 ticket full | -4 email repeat | -5 galat ticket | -6 code takkar
    IF @Action = 'CREATE'
    BEGIN
        DECLARE @Status NVARCHAR(15), @Closed BIT, @Max INT,
                @RegStart DATETIME2, @RegEnd DATETIME2, @EventEnd DATETIME,
                @TicketQty INT, @NewId INT;

        BEGIN TRY
            BEGIN TRAN;

            SELECT @Status = Status, @Closed = RegistrationClosed, @Max = MaxRegistrations,
                   @RegStart = RegStartAt, @RegEnd = RegEndAt,
                   @EventEnd = CAST(EventDate AS DATETIME) + CAST(EndTime AS DATETIME)
            FROM Events WITH (UPDLOCK, HOLDLOCK)
            WHERE Id = @EventId AND IsDeleted = 0;

            IF @Status IS NULL OR @Status <> 'Published' OR @Closed = 1
               OR @RegStart IS NULL OR @RegEnd IS NULL
               OR @Now < @RegStart OR @Now > @RegEnd OR @Now > @EventEnd
            BEGIN ROLLBACK; SELECT -1; RETURN; END

            SELECT @TicketQty = Quantity FROM TicketCategories
            WHERE Id = @TicketCategoryId AND EventId = @EventId;
            IF @TicketQty IS NULL BEGIN ROLLBACK; SELECT -5; RETURN; END

            IF EXISTS (SELECT 1 FROM Registrations WHERE EventId = @EventId AND Email = @Email)
            BEGIN ROLLBACK; SELECT -4; RETURN; END

            IF (SELECT COUNT(*) FROM Registrations WHERE EventId = @EventId) >= @Max
            BEGIN ROLLBACK; SELECT -2; RETURN; END

            IF (SELECT COUNT(*) FROM Registrations WHERE TicketCategoryId = @TicketCategoryId) >= @TicketQty
            BEGIN ROLLBACK; SELECT -3; RETURN; END

            INSERT INTO Registrations (EventId, TicketCategoryId, RegistrationCode, FullName, Email, Phone)
            VALUES (@EventId, @TicketCategoryId, @RegistrationCode, @FullName, @Email, @Phone);

            SET @NewId = CAST(SCOPE_IDENTITY() AS INT);

            INSERT INTO RegistrationAnswers (RegistrationId, FormFieldId, FieldLabel, Value)
            SELECT @NewId, j.FormFieldId, j.FieldLabel, j.Value
            FROM OPENJSON(ISNULL(@AnswersJson, '[]'))
                 WITH (FormFieldId INT           '$.FormFieldId',
                       FieldLabel  NVARCHAR(150) '$.FieldLabel',
                       Value       NVARCHAR(MAX) '$.Value') AS j;

            COMMIT;
            SELECT @NewId;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK;

            IF ERROR_NUMBER() IN (2601, 2627) AND ERROR_MESSAGE() LIKE '%UQ_Reg_Code%'
            BEGIN SELECT -6; RETURN; END

            IF ERROR_NUMBER() IN (2601, 2627) AND ERROR_MESSAGE() LIKE '%UQ_Reg_EventEmail%'
            BEGIN SELECT -4; RETURN; END

            ;THROW;
        END CATCH
        RETURN;
    END

    -- ===== Naye actions (Step 8). Sab me event ka OrganizationId se join hai =====

    -- Filter ke hisaab se kitne participants (pagination ke liye)
    IF @Action = 'SEARCH_COUNT'
    BEGIN
        SELECT COUNT(*)
        FROM Registrations r
        JOIN Events e ON e.Id = r.EventId
        WHERE e.Id = @EventId AND e.OrganizationId = @OrganizationId AND e.IsDeleted = 0
          AND (@TicketCategoryId IS NULL OR r.TicketCategoryId = @TicketCategoryId)
          AND (@FromUtc IS NULL OR r.CreatedAt >= @FromUtc)
          AND (@ToUtc   IS NULL OR r.CreatedAt <  @ToUtc)
          AND (@Search IS NULL
               OR r.FullName LIKE '%' + @Search + '%'
               OR r.Email LIKE '%' + @Search + '%'
               OR r.Phone LIKE '%' + @Search + '%'
               OR r.RegistrationCode LIKE '%' + @Search + '%');
        RETURN;
    END

    -- Participants ka ek page (naye pehle)
    IF @Action = 'SEARCH'
    BEGIN
        SELECT r.Id, r.RegistrationCode, r.FullName, r.Email, r.Phone, r.CreatedAt, t.Name AS TicketName
        FROM Registrations r
        JOIN Events e           ON e.Id = r.EventId
        JOIN TicketCategories t ON t.Id = r.TicketCategoryId
        WHERE e.Id = @EventId AND e.OrganizationId = @OrganizationId AND e.IsDeleted = 0
          AND (@TicketCategoryId IS NULL OR r.TicketCategoryId = @TicketCategoryId)
          AND (@FromUtc IS NULL OR r.CreatedAt >= @FromUtc)
          AND (@ToUtc   IS NULL OR r.CreatedAt <  @ToUtc)
          AND (@Search IS NULL
               OR r.FullName LIKE '%' + @Search + '%'
               OR r.Email LIKE '%' + @Search + '%'
               OR r.Phone LIKE '%' + @Search + '%'
               OR r.RegistrationCode LIKE '%' + @Search + '%')
        ORDER BY r.CreatedAt DESC, r.Id DESC
        OFFSET (@PageNumber - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
        RETURN;
    END

    IF @Action = 'GET_DETAIL'
    BEGIN
        SELECT r.Id, r.RegistrationCode, r.FullName, r.Email, r.Phone, r.CreatedAt, t.Name AS TicketName
        FROM Registrations r
        JOIN Events e           ON e.Id = r.EventId
        JOIN TicketCategories t ON t.Id = r.TicketCategoryId
        WHERE r.Id = @Id AND e.Id = @EventId AND e.OrganizationId = @OrganizationId AND e.IsDeleted = 0;
        RETURN;
    END

    -- Ek participant ke form ke jawab (label snapshot ke saath)
    IF @Action = 'GET_ANSWERS'
    BEGIN
        SELECT a.FieldLabel, a.Value
        FROM RegistrationAnswers a
        JOIN Registrations r ON r.Id = a.RegistrationId
        JOIN Events e        ON e.Id = r.EventId
        WHERE a.RegistrationId = @Id AND e.Id = @EventId
          AND e.OrganizationId = @OrganizationId AND e.IsDeleted = 0
        ORDER BY a.Id;
        RETURN;
    END

    -- CSV export ke liye event ke saare jawab
    IF @Action = 'GET_ANSWERS_BY_EVENT'
    BEGIN
        SELECT a.RegistrationId, a.FieldLabel, a.Value
        FROM RegistrationAnswers a
        JOIN Registrations r ON r.Id = a.RegistrationId
        JOIN Events e        ON e.Id = r.EventId
        WHERE e.Id = @EventId AND e.OrganizationId = @OrganizationId AND e.IsDeleted = 0
        ORDER BY a.Id;
        RETURN;
    END

    -- Chart: roz ke registrations (din IST ke hisaab se)
    IF @Action = 'DAILY_COUNTS'
    BEGIN
        SELECT CAST(DATEADD(MINUTE, @OffsetMinutes, r.CreatedAt) AS DATE) AS [Day], COUNT(*) AS Total
        FROM Registrations r
        JOIN Events e ON e.Id = r.EventId
        WHERE e.Id = @EventId AND e.OrganizationId = @OrganizationId AND e.IsDeleted = 0
          AND r.CreatedAt >= @FromUtc
        GROUP BY CAST(DATEADD(MINUTE, @OffsetMinutes, r.CreatedAt) AS DATE)
        ORDER BY [Day];
        RETURN;
    END

    ;THROW 50000, 'Invalid @Action for sp_Registration', 1;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_TicketCategory]    Script Date: 12/11/2026 4:16:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_TicketCategory]
    @Action   NVARCHAR(30),
    @Id       INT           = NULL,
    @EventId  INT           = NULL,
    @Name     NVARCHAR(100) = NULL,
    @Quantity INT           = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Action = 'GET_BY_EVENT'
    BEGIN
        SELECT t.Id, t.EventId, t.Name, t.Quantity, t.SortOrder,
               (SELECT COUNT(*) FROM Registrations r WHERE r.TicketCategoryId = t.Id) AS RegisteredCount
        FROM TicketCategories t
        WHERE t.EventId = @EventId
        ORDER BY t.SortOrder, t.Id;
        RETURN;
    END

    -- Naya Id, ya -1 agar is event me yahi naam pehle se hai
    IF @Action = 'ADD'
    BEGIN
        IF EXISTS (SELECT 1 FROM TicketCategories WHERE EventId = @EventId AND Name = @Name)
        BEGIN SELECT -1; RETURN; END

        INSERT INTO TicketCategories (EventId, Name, Quantity, SortOrder)
        VALUES (@EventId, @Name, @Quantity,
                ISNULL((SELECT MAX(SortOrder) FROM TicketCategories WHERE EventId = @EventId), 0) + 1);
        SELECT CAST(SCOPE_IDENTITY() AS INT);
        RETURN;
    END

    -- Result: 1 = ho gaya, 0 = nahi mila, -1 = naam repeat, -2 = quantity registered logon se kam
    IF @Action = 'UPDATE'
    BEGIN
        IF EXISTS (SELECT 1 FROM TicketCategories WHERE EventId = @EventId AND Name = @Name AND Id <> @Id)
        BEGIN SELECT -1; RETURN; END

        IF @Quantity < (SELECT COUNT(*) FROM Registrations WHERE TicketCategoryId = @Id)
        BEGIN SELECT -2; RETURN; END

        UPDATE TicketCategories SET Name = @Name, Quantity = @Quantity
        WHERE Id = @Id AND EventId = @EventId;
        SELECT @@ROWCOUNT;
        RETURN;
    END

    -- Result: 1 = delete hua, 0 = nahi mila, -2 = registrations hain, delete nahi ho sakta
    IF @Action = 'DELETE'
    BEGIN
        IF EXISTS (SELECT 1 FROM Registrations WHERE TicketCategoryId = @Id)
        BEGIN SELECT -2; RETURN; END

        DELETE FROM TicketCategories WHERE Id = @Id AND EventId = @EventId;
        SELECT @@ROWCOUNT;
        RETURN;
    END

    ;THROW 50000, 'Invalid @Action for sp_TicketCategory', 1;
END
GO


