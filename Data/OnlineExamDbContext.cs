using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Data
{
    public class OnlineExamDbContext : DbContext
    {
        public OnlineExamDbContext(DbContextOptions<OnlineExamDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Choice> Choices { get; set; }
        public DbSet<ExamQuestion> ExamQuestions { get; set; }
        public DbSet<Attempt> Attempts { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<AnswerChoice> AnswerChoices { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Relationships to prevent multiple cascade paths
            modelBuilder.Entity<Question>()
                .HasMany(q => q.Choices)
                .WithOne(c => c.Question)
                .HasForeignKey(c => c.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Exam>()
                .HasMany(e => e.ExamQuestions)
                .WithOne(eq => eq.Exam)
                .HasForeignKey(eq => eq.ExamId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Question>()
                .HasMany(q => q.ExamQuestions)
                .WithOne(eq => eq.Question)
                .HasForeignKey(eq => eq.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Attempt>()
                .HasMany(a => a.Answers)
                .WithOne(ans => ans.Attempt)
                .HasForeignKey(ans => ans.AttemptId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Answer>()
                .HasMany(a => a.AnswerChoices)
                .WithOne(ac => ac.Answer)
                .HasForeignKey(ac => ac.AnswerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Users -> Attempts (Restrict)
            modelBuilder.Entity<User>()
                .HasMany(u => u.Attempts)
                .WithOne(a => a.User)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Answers graded_by -> Users (Restrict)
            modelBuilder.Entity<Answer>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(a => a.GradedBy)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

}
