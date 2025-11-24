using System;
using System.Collections.Generic;
using ContactsManager.Core.Domain.IdentityEntities;
using Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
namespace Entities
{
    /*change this into IdentityDbCintext
    //public class ApplicationDbContext:DbContext
    //{
    //    public ApplicationDbContext(DbContextOptions options):base(options) 
    //    {

    //    }


    //    public virtual DbSet<Country> Countries { get; set; }
    //    public virtual DbSet<Person> Persons { get; set; }

    //    protected override void OnModelCreating(ModelBuilder modelBuilder)
    //    {
    //        base.OnModelCreating(modelBuilder);

    //        modelBuilder.Entity<Country>().ToTable("Countries");
    //        modelBuilder.Entity<Person>().ToTable("Persons");

    //        //Seed to Countries and Persons
    //        //string countryJson = System.IO.File.ReadAllText("countries.json");
    //        //string personJson = System.IO.File.ReadAllText("persons.json");

    //        //List<Country>? countries = System.Text.Json.JsonSerializer.Deserialize<List<Country>>(countryJson);
    //        //List<Person>? persons = System.Text.Json.JsonSerializer.Deserialize<List<Person>>(personJson);

    //        //foreach (var country in countries!)
    //        //{
    //        //    modelBuilder.Entity<Country>()
    //        //       .HasData(country);

    //        //}
    //        //foreach (var person in persons!)
    //        //{
    //        //    modelBuilder.Entity<Person>()
    //        //    .HasData(person);

    //        //}
    //        //modelBuilder.Entity<Country>().HasData(new Country()
    //        //{
    //        //    CountryID = Guid.NewGuid(),
    //        //    CountryName = "Sample"
    //        //});

    //        //Fluent API
    //        modelBuilder.Entity<Person>().Property(temp => temp.TIN)
    //            .HasColumnName("TaxIdentificationNumber")
    //            .HasColumnType("varchar(8)")
    //            .HasDefaultValue("ABC12345");

    //        //modelBuilder.Entity<Person>()
    //        //    .HasIndex(temp => temp.TIN)
    //        //    .IsUnique();

    //        modelBuilder.Entity<Person>().ToTable(t=>t.HasCheckConstraint("CHk_TIN", "len([TaxIdentificationNumber]) = 8"));

    //        //Table Reations  also possible to do like this other than doing it from model
    //        //modelBuilder.Entity<Person>(entitie =>
    //        //{
    //        //    entitie.HasOne<Country>(p => p.Country)
    //        //    .WithMany(c => c.Persons)
    //        //    .HasForeignKey(p => p.CountryID);
    //        //});
    //    }
    //    public List<Person> sp_GetAllPersons()
    //    {
    //        return Persons.FromSqlRaw("EXECUTE dbo.GetAllPersons").ToList();
    //    }

    //    public int sp_InsertPerson(Person person)
    //    {
    //        SqlParameter[] parameters = new SqlParameter[]
    //        {
    //            new SqlParameter("@PersonID",person.PersonID),
    //            new SqlParameter("@PersonName",person.PersonName),
    //            new SqlParameter("@Email",person.Email),
    //            new SqlParameter("@DateOfBirth",person.DateOfBirth),
    //            new SqlParameter("@Gender",person.Gender),
    //            new SqlParameter("@CountryID",person.CountryID),
    //            new SqlParameter("@Address",person.Address),
    //            new SqlParameter("@ReciveNewsLetters",person.ReciveNewsLetters)
    //        };
    //       return Database.ExecuteSqlRaw("EXECUTE [dbo].[InsertPerson]  @PersonID,@PersonName,@Email,@DateOfBirth,@Gender,@CountryID,@Address,@ReciveNewsLetters ",parameters);
    //    }
    }*/

    //in IdentityDbContext first identityuser, than identityRole and dataType of Identityuser id
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser,ApplicationRole,Guid>
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }


        public virtual DbSet<Country> Countries { get; set; }
        public virtual DbSet<Person> Persons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Country>().ToTable("Countries");
            modelBuilder.Entity<Person>().ToTable("Persons");

            //Seed to Countries and Persons
            //string countryJson = System.IO.File.ReadAllText("countries.json");
            //string personJson = System.IO.File.ReadAllText("persons.json");

            //List<Country>? countries = System.Text.Json.JsonSerializer.Deserialize<List<Country>>(countryJson);
            //List<Person>? persons = System.Text.Json.JsonSerializer.Deserialize<List<Person>>(personJson);

            //foreach (var country in countries!)
            //{
            //    modelBuilder.Entity<Country>()
            //       .HasData(country);

            //}
            //foreach (var person in persons!)
            //{
            //    modelBuilder.Entity<Person>()
            //    .HasData(person);

            //}
            //modelBuilder.Entity<Country>().HasData(new Country()
            //{
            //    CountryID = Guid.NewGuid(),
            //    CountryName = "Sample"
            //});

            //Fluent API
            modelBuilder.Entity<Person>().Property(temp => temp.TIN)
                .HasColumnName("TaxIdentificationNumber")
                .HasColumnType("varchar(8)")
                .HasDefaultValue("ABC12345");

            //modelBuilder.Entity<Person>()
            //    .HasIndex(temp => temp.TIN)
            //    .IsUnique();

            modelBuilder.Entity<Person>().ToTable(t => t.HasCheckConstraint("CHk_TIN", "len([TaxIdentificationNumber]) = 8"));

            //Table Reations  also possible to do like this other than doing it from model
            //modelBuilder.Entity<Person>(entitie =>
            //{
            //    entitie.HasOne<Country>(p => p.Country)
            //    .WithMany(c => c.Persons)
            //    .HasForeignKey(p => p.CountryID);
            //});
        }
        public List<Person> sp_GetAllPersons()
        {
            return Persons.FromSqlRaw("EXECUTE dbo.GetAllPersons").ToList();
        }

        public int sp_InsertPerson(Person person)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PersonID",person.PersonID),
                new SqlParameter("@PersonName",person.PersonName),
                new SqlParameter("@Email",person.Email),
                new SqlParameter("@DateOfBirth",person.DateOfBirth),
                new SqlParameter("@Gender",person.Gender),
                new SqlParameter("@CountryID",person.CountryID),
                new SqlParameter("@Address",person.Address),
                new SqlParameter("@ReciveNewsLetters",person.ReciveNewsLetters)
            };
            return Database.ExecuteSqlRaw("EXECUTE [dbo].[InsertPerson]  @PersonID,@PersonName,@Email,@DateOfBirth,@Gender,@CountryID,@Address,@ReciveNewsLetters ", parameters);
        }
    }
}


