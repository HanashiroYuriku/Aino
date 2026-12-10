using System.Reflection;
using Aino.Application.Common;
using Aino.Domain.Entities;
using Aino.Infrastructure;
using Aino.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using NetArchTest.Rules;
// xUnit v3 juga punya TestResult, jadi dialias biar gak bentrok
using ArchTestResult = NetArchTest.Rules.TestResult;

namespace Aino.ArchitectureTests;

// test ini yang "ngunci" arsitektur: kalo ada layer yang nyelonong referensi layer lain, build CI jadi merah
public class LayerDependencyTests
{
    private const string DomainNamespace = "Aino.Domain";
    private const string ApplicationNamespace = "Aino.Application";
    private const string InfrastructureNamespace = "Aino.Infrastructure";
    private const string WebNamespace = "Aino.Web";

    private const string EntityFrameworkNamespace = "Microsoft.EntityFrameworkCore";
    private const string AspNetCoreNamespace = "Microsoft.AspNetCore";

    private static readonly Assembly DomainAssembly = typeof(BaseEntity).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(Result).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(DependencyInjection).Assembly;
    private static readonly Assembly WebAssembly = typeof(HomeController).Assembly;

    [Fact]
    public void Domain_ShouldNotDependOnOtherLayersOrFrameworks()
    {
        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                ApplicationNamespace,
                InfrastructureNamespace,
                WebNamespace,
                EntityFrameworkNamespace,
                AspNetCoreNamespace)
            .GetResult();

        AssertSuccessful(result);
    }

    [Fact]
    public void Application_ShouldOnlyDependOnDomain()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                InfrastructureNamespace,
                WebNamespace,
                EntityFrameworkNamespace,
                AspNetCoreNamespace)
            .GetResult();

        AssertSuccessful(result);
    }

    [Fact]
    public void Infrastructure_ShouldNotDependOnWeb()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .ShouldNot()
            .HaveDependencyOn(WebNamespace)
            .GetResult();

        AssertSuccessful(result);
    }

    [Fact]
    public void Controllers_ShouldNotDependOnInfrastructure()
    {
        // controller cuma boleh ngobrol sama Application, gak boleh nyentuh DbContext / repository langsung
        var result = Types.InAssembly(WebAssembly)
            .That()
            .Inherit(typeof(ControllerBase))
            .ShouldNot()
            .HaveDependencyOn(InfrastructureNamespace)
            .GetResult();

        AssertSuccessful(result);
    }

    // biar kalo gagal, pesannya langsung nyebut class mana yang ngelanggar
    private static void AssertSuccessful(ArchTestResult result)
    {
        var violations = result.FailingTypeNames ?? [];

        Assert.True(result.IsSuccessful, $"Melanggar aturan layer: {string.Join(", ", violations)}");
    }
}
