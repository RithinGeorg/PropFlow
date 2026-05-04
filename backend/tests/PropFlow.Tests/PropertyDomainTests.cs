using Microsoft.VisualStudio.TestTools.UnitTesting;
using PropFlow.Domain.Entities;
using PropFlow.Domain.Enums;
using PropFlow.Domain.Events;

namespace PropFlow.Tests;

[TestClass]
public sealed class PropertyDomainTests
{
    [TestMethod]
    public void Create_ValidProperty_RaisesPropertyCreatedEvent()
    {
        var property = Property.Create("1 Test Street", "Robina", "QLD", "4226", 650);

        Assert.AreEqual("1 Test Street", property.Address);
        Assert.AreEqual(PropertyStatus.Available, property.Status);
        Assert.AreEqual(1, property.DomainEvents.Count);
        Assert.IsInstanceOfType(property.DomainEvents.Single(), typeof(PropertyCreatedDomainEvent));
    }

    [TestMethod]
    public void StartLease_WhenNoActiveLease_MarksPropertyAsOccupied()
    {
        var property = Property.Create("1 Test Street", "Robina", "QLD", "4226", 650);

        property.StartLease("Tenant One", DateTime.UtcNow, DateTime.UtcNow.AddMonths(12), 690);

        Assert.AreEqual(PropertyStatus.Occupied, property.Status);
        Assert.AreEqual(690, property.WeeklyRent);
        Assert.AreEqual(1, property.Leases.Count);
    }

    [TestMethod]
    public void StartLease_WhenActiveLeaseExists_ThrowsException()
    {
        var property = Property.Create("1 Test Street", "Robina", "QLD", "4226", 650);
        property.StartLease("Tenant One", DateTime.UtcNow, DateTime.UtcNow.AddMonths(12), 690);

        Assert.ThrowsException<InvalidOperationException>(() =>
            property.StartLease("Tenant Two", DateTime.UtcNow, DateTime.UtcNow.AddMonths(12), 700));
    }

    [TestMethod]
    public void RaiseMaintenanceRequest_ValidRequest_AddsOpenRequestAndRaisesEvent()
    {
        var property = Property.Create("1 Test Street", "Robina", "QLD", "4226", 650);

        var request = property.RaiseMaintenanceRequest("Broken tap", "Kitchen tap is leaking.", MaintenancePriority.Medium);

        Assert.AreEqual(MaintenanceStatus.Open, request.Status);
        Assert.AreEqual(1, property.MaintenanceRequests.Count);
        Assert.IsTrue(property.DomainEvents.Any(e => e is MaintenanceRequestRaisedDomainEvent));
    }
}
