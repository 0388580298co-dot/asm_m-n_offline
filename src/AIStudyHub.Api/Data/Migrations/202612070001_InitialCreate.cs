using AIStudyHub.Api.Data;using Microsoft.EntityFrameworkCore.Infrastructure;using Microsoft.EntityFrameworkCore.Migrations;
namespace AIStudyHub.Api.Data.Migrations;
[DbContext(typeof(AppDbContext))]
[Migration("202612070001_InitialCreate")]
public sealed class InitialCreate:Migration{
protected override void Up(MigrationBuilder m){m.Sql("""
CREATE TABLE [AspNetRoles]([Id] nvarchar(450) NOT NULL,[Name] nvarchar(256) NULL,[NormalizedName] nvarchar(256) NULL,[ConcurrencyStamp] nvarchar(max) NULL,CONSTRAINT [PK_AspNetRoles] PRIMARY KEY([Id]));
CREATE TABLE [AspNetUsers]([Id] nvarchar(450) NOT NULL,[UserName] nvarchar(256) NULL,[NormalizedUserName] nvarchar(256) NULL,[Email] nvarchar(256) NULL,[NormalizedEmail] nvarchar(256) NULL,[EmailConfirmed] bit NOT NULL,[PasswordHash] nvarchar(max) NULL,[SecurityStamp] nvarchar(max) NULL,[ConcurrencyStamp] nvarchar(max) NULL,[PhoneNumber] nvarchar(max) NULL,[PhoneNumberConfirmed] bit NOT NULL,[TwoFactorEnabled] bit NOT NULL,[LockoutEnd] datetimeoffset NULL,[LockoutEnabled] bit NOT NULL,[AccessFailedCount] int NOT NULL,[FullName] nvarchar(max) NOT NULL,[AvatarUrl] nvarchar(max) NULL,[Bio] nvarchar(max) NULL,[LearningGoal] nvarchar(max) NULL,[CreatedAt] datetime2 NOT NULL,[IsActive] bit NOT NULL,CONSTRAINT [PK_AspNetUsers] PRIMARY KEY([Id]));
CREATE TABLE [Courses]([Id] int IDENTITY(1,1) NOT NULL,[Title] nvarchar(max) NOT NULL,[Description] nvarchar(max) NOT NULL,[Category] nvarchar(max) NOT NULL,[Level] nvarchar(max) NOT NULL,[Price] decimal(18,2) NOT NULL,[Thumbnail] nvarchar(max) NULL,[IsPublished] bit NOT NULL,[CreatedAt] datetime2 NOT NULL,[MentorId] nvarchar(450) NOT NULL,CONSTRAINT [PK_Courses] PRIMARY KEY([Id]),CONSTRAINT [FK_Courses_AspNetUsers_MentorId] FOREIGN KEY([MentorId]) REFERENCES [AspNetUsers]([Id]) ON DELETE NO ACTION);
CREATE TABLE [AspNetRoleClaims]([Id] int IDENTITY(1,1) NOT NULL,[RoleId] nvarchar(450) NOT NULL,[ClaimType] nvarchar(max) NULL,[ClaimValue] nvarchar(max) NULL,CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY([Id]),CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY([RoleId]) REFERENCES [AspNetRoles]([Id]) ON DELETE CASCADE);
CREATE TABLE [AspNetUserClaims]([Id] int IDENTITY(1,1) NOT NULL,[UserId] nvarchar(450) NOT NULL,[ClaimType] nvarchar(max) NULL,[ClaimValue] nvarchar(max) NULL,CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY([Id]),CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE);
CREATE TABLE [AspNetUserLogins]([LoginProvider] nvarchar(128) NOT NULL,[ProviderKey] nvarchar(128) NOT NULL,[ProviderDisplayName] nvarchar(max) NULL,[UserId] nvarchar(450) NOT NULL,CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY([LoginProvider],[ProviderKey]),CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE);
CREATE TABLE [AspNetUserRoles]([UserId] nvarchar(450) NOT NULL,[RoleId] nvarchar(450) NOT NULL,CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY([UserId],[RoleId]),CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE,CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY([RoleId]) REFERENCES [AspNetRoles]([Id]) ON DELETE CASCADE);
CREATE TABLE [AspNetUserTokens]([UserId] nvarchar(450) NOT NULL,[LoginProvider] nvarchar(128) NOT NULL,[Name] nvarchar(128) NOT NULL,[Value] nvarchar(max) NULL,CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY([UserId],[LoginProvider],[Name]),CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE);
CREATE TABLE [Lessons]([Id] int IDENTITY(1,1) NOT NULL,[CourseId] int NOT NULL,[Title] nvarchar(max) NOT NULL,[Content] nvarchar(max) NOT NULL,[Order] int NOT NULL,[DurationMinutes] int NOT NULL,CONSTRAINT [PK_Lessons] PRIMARY KEY([Id]),CONSTRAINT [FK_Lessons_Courses_CourseId] FOREIGN KEY([CourseId]) REFERENCES [Courses]([Id]) ON DELETE CASCADE);
CREATE TABLE [Enrollments]([Id] int IDENTITY(1,1) NOT NULL,[CourseId] int NOT NULL,[StudentId] nvarchar(450) NOT NULL,[EnrolledAt] datetime2 NOT NULL,[ProgressPercent] int NOT NULL,CONSTRAINT [PK_Enrollments] PRIMARY KEY([Id]),CONSTRAINT [FK_Enrollments_Courses_CourseId] FOREIGN KEY([CourseId]) REFERENCES [Courses]([Id]) ON DELETE CASCADE,CONSTRAINT [FK_Enrollments_AspNetUsers_StudentId] FOREIGN KEY([StudentId]) REFERENCES [AspNetUsers]([Id]) ON DELETE NO ACTION);
CREATE TABLE [LessonProgresses]([Id] int IDENTITY(1,1) NOT NULL,[LessonId] int NOT NULL,[StudentId] nvarchar(450) NOT NULL,[IsCompleted] bit NOT NULL,[CompletedAt] datetime2 NULL,[UpdatedAt] datetime2 NOT NULL,CONSTRAINT [PK_LessonProgresses] PRIMARY KEY([Id]),CONSTRAINT [FK_LessonProgresses_Lessons_LessonId] FOREIGN KEY([LessonId]) REFERENCES [Lessons]([Id]) ON DELETE CASCADE,CONSTRAINT [FK_LessonProgresses_AspNetUsers_StudentId] FOREIGN KEY([StudentId]) REFERENCES [AspNetUsers]([Id]) ON DELETE NO ACTION);
CREATE TABLE [DiscussionPosts]([Id] int IDENTITY(1,1) NOT NULL,[CourseId] int NOT NULL,[UserId] nvarchar(450) NOT NULL,[Content] nvarchar(max) NOT NULL,[CreatedAt] datetime2 NOT NULL,CONSTRAINT [PK_DiscussionPosts] PRIMARY KEY([Id]),CONSTRAINT [FK_DiscussionPosts_Courses_CourseId] FOREIGN KEY([CourseId]) REFERENCES [Courses]([Id]) ON DELETE CASCADE,CONSTRAINT [FK_DiscussionPosts_AspNetUsers_UserId] FOREIGN KEY([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE NO ACTION);
CREATE TABLE [RefreshTokens]([Id] int IDENTITY(1,1) NOT NULL,[UserId] nvarchar(max) NOT NULL,[TokenHash] nvarchar(max) NOT NULL,[ExpiresAt] datetime2 NOT NULL,[CreatedAt] datetime2 NOT NULL,[RevokedAt] datetime2 NULL,[ReplacedByHash] nvarchar(max) NULL,CONSTRAINT [PK_RefreshTokens] PRIMARY KEY([Id]));
CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims]([RoleId]);
CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles]([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims]([UserId]);
CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins]([UserId]);
CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles]([RoleId]);
CREATE INDEX [EmailIndex] ON [AspNetUsers]([NormalizedEmail]);
CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers]([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
CREATE INDEX [IX_Courses_IsPublished_Level_Category] ON [Courses]([IsPublished],[Level],[Category]);
CREATE INDEX [IX_Courses_MentorId] ON [Courses]([MentorId]);
CREATE UNIQUE INDEX [IX_Lessons_CourseId_Order] ON [Lessons]([CourseId],[Order]);
CREATE UNIQUE INDEX [IX_Enrollments_StudentId_CourseId] ON [Enrollments]([StudentId],[CourseId]);
CREATE INDEX [IX_Enrollments_CourseId] ON [Enrollments]([CourseId]);
CREATE UNIQUE INDEX [IX_LessonProgresses_StudentId_LessonId] ON [LessonProgresses]([StudentId],[LessonId]);
CREATE INDEX [IX_LessonProgresses_LessonId] ON [LessonProgresses]([LessonId]);
CREATE INDEX [IX_DiscussionPosts_CourseId] ON [DiscussionPosts]([CourseId]);
CREATE INDEX [IX_DiscussionPosts_UserId] ON [DiscussionPosts]([UserId]);
CREATE UNIQUE INDEX [IX_RefreshTokens_TokenHash] ON [RefreshTokens]([TokenHash]);
""");}
protected override void Down(MigrationBuilder m){m.Sql("""
DROP TABLE IF EXISTS [DiscussionPosts];DROP TABLE IF EXISTS [LessonProgresses];DROP TABLE IF EXISTS [Enrollments];DROP TABLE IF EXISTS [Lessons];DROP TABLE IF EXISTS [RefreshTokens];DROP TABLE IF EXISTS [Courses];DROP TABLE IF EXISTS [AspNetUserTokens];DROP TABLE IF EXISTS [AspNetUserRoles];DROP TABLE IF EXISTS [AspNetUserLogins];DROP TABLE IF EXISTS [AspNetUserClaims];DROP TABLE IF EXISTS [AspNetRoleClaims];DROP TABLE IF EXISTS [AspNetUsers];DROP TABLE IF EXISTS [AspNetRoles];
""");}
}