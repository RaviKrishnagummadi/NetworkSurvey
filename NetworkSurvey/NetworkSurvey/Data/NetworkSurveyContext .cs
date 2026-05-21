using Microsoft.EntityFrameworkCore;
using NetworkSurvey.Models;
using System.Drawing;
using System.Net.NetworkInformation;

namespace NetworkSurvey.Data
{
    public class NetworkSurveyContext : DbContext
    {
        public NetworkSurveyContext(DbContextOptions<NetworkSurveyContext> options)
            : base(options)
        {
        }

        public DbSet<Busbar> Busbar { get; set; }

        public DbSet<Meter> Meter { get; set; }

        public DbSet<HTCable> HTCable { get; set; }

        public DbSet<CableJoint> CableJoints { get; set; }


        public DbSet<HTLine> HTLine { get; set; }

        public DbSet<Pillar> Pillar { get; set; }

        public DbSet<FaultPassageIndicator> FaultPassageIndicator { get; set; }

        public DbSet<LightningArrestor> LightningArrestor { get; set; }

        public DbSet<Fuse> Fuse { get; set; }

        public DbSet<SwitchAsset> SwitchAsset { get; set; }


        public DbSet<DistributionTransformer> DistributionTransformer { get; set; }

        public DbSet<LTCable> LTCable { get; set; }

        public DbSet<LTLine> LTLine { get; set; }

        public DbSet<SupportStructure> SupportStructur { get; set; }


        public DbSet<GenerationPoint> GenerationPoint { get; set; }

        public DbSet<ChargingStation> ChargingStation { get; set; }

        public DbSet<CTPTUnit> CTPTUnit { get; set; }

        public DbSet<CSS> CSS { get; set; }

        public DbSet<RingMainUnit> RingMainUnit { get; set; }

        }
}




