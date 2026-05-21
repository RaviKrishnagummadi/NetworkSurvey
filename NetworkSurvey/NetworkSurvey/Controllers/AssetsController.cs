using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Data;
using NetworkSurvey.Models;
using NpgsqlTypes;

namespace NetworkSurvey.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetsController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public AssetsController(IConfiguration configuration, IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
        }

        private NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }

        #region Busbar Logic

        [HttpGet("busbars")]
        public async Task<IActionResult> GetAllBusbars()
        {
            List<Busbar> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"proc_GetAllBusbars\"()", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read()) list.Add(ReadBusbar(dr));
            return Ok(list);
        }

        [HttpGet("busbars/{id}")]
        public async Task<IActionResult> GetBusbarById(int id)
        {
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"proc_GetBusbarById\"(@p_id)", con);
            cmd.Parameters.AddWithValue("p_id", id);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            if (!dr.Read()) return NotFound("Busbar not found");
            return Ok(ReadBusbar(dr));
        }

        
        [HttpPost("busbars")]
        public async Task<IActionResult> InsertBusbar([FromBody] Busbar busbar)
        {
            try
            {
                string? imagePath = await SaveImage(busbar.ImageBase64, "Busbar");
                using NpgsqlConnection con = GetConnection();
                string sql = "SELECT public.\"proc_InsertBusbar\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapBusbarParameters(cmd, busbar, imagePath, true);
                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "Busbar inserted successfully", path = imagePath });
            }
            catch (Exception ex)
            {
                return BadRequest("Insert Error: " + ex.Message);
            }
        }

        [HttpPut("busbars/{id}")]
        public async Task<IActionResult> UpdateBusbar(int id, [FromBody] Busbar busbar)
        {
            try
            {
                string? imagePath = !string.IsNullOrEmpty(busbar.ImageBase64)
                                    ? await SaveImage(busbar.ImageBase64, "Busbar")
                                    : busbar.ImageUrl;

                using NpgsqlConnection con = GetConnection();
                string sql = "SELECT public.\"proc_UpdateBusbar\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25)";

                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = id });
                MapBusbarParameters(cmd, busbar, imagePath, false);

                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();

                return Ok(new { message = "Busbar updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest("Update Error: " + ex.Message);
            }
        }
            private void MapBusbarParameters(NpgsqlCommand cmd, Busbar b, string? path, bool isInsert)
            {
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)b.BusbarInstallLocation ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)b.FeederCode ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)b.FeederName ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)b.SubType ?? DBNull.Value });

                decimal vVal;
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Numeric, Value = decimal.TryParse(b.VoltageKV, out vVal) ? vVal : DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)b.RatedAmps ?? DBNull.Value });

                int pVal;
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = int.TryParse(b.Phase, out pVal) ? pVal : DBNull.Value });

                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)b.BusbarType ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)b.BusbarShape ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)b.ConductorMaterial ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)b.TracingStatus ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)b.Town ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)b.SectionCode ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Numeric, Value = (object?)b.ShapeLength ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)b.Panchayath ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)b.Village ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)b.SurveyDate ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)b.SurveyedBy ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)b.SurveyorRemarks ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)b.StartLatitude ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)b.StartLongitude ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)b.EndLatitude ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)b.EndLongitude ?? DBNull.Value });
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });
            }
        private Busbar ReadBusbar(NpgsqlDataReader dr)
        {
            return new Busbar
            {
                BusbarId = dr["BusbarID"] != DBNull.Value ? Convert.ToInt32(dr["BusbarID"]) : 0,
                BusbarInstallLocation = dr["BusbarInstallLocation"]?.ToString(),
                FeederCode = dr["FeederCode"] != DBNull.Value ? Convert.ToInt32(dr["FeederCode"]) : null,
                FeederName = dr["FeederName"]?.ToString(),
                SubType = dr["SubType"]?.ToString(),

                // VoltageKV is smallint in DB, mapped to short? in Model
                VoltageKV = dr["VoltageKV"] == DBNull.Value ? null : dr["VoltageKV"].ToString(),

                // RatedAmps is smallint in DB, mapped to short? in Model
                RatedAmps = dr["RatedAmps"] != DBNull.Value ? Convert.ToInt16(dr["RatedAmps"]) : null,

                // Phase is smallint in DB, handled as string for the model property
                Phase = dr["Phase"]?.ToString(),

                // BusbarType is smallint in DB, mapped to short? in Model
                BusbarType = dr["BusbarType"] != DBNull.Value ? Convert.ToInt16(dr["BusbarType"]) : null,

                BusbarShape = dr["BusbarShape"]?.ToString(),
                ConductorMaterial = dr["ConductorMaterial"]?.ToString(),
                TracingStatus = dr["TracingStatus"]?.ToString(),
                Town = dr["Town"]?.ToString(),
                SectionCode = dr["SectionCode"] != DBNull.Value ? Convert.ToInt32(dr["SectionCode"]) : null,

                // ShapeLength is double precision in DB, mapped to double? in Model
                ShapeLength = dr["ShapeLength"] != DBNull.Value ? Convert.ToDouble(dr["ShapeLength"]) : null,

                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),

                // FIX: Handle System.DateOnly to DateTime conversion for SurveyDate (PostgreSQL 'date' type)
                SurveyDate = dr["SurveyDate"] != DBNull.Value
                    ? ((DateOnly)dr["SurveyDate"]).ToDateTime(TimeOnly.MinValue)
                    : null,

                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),

                // Coordinates (Double Precision in DB)
                StartLatitude = dr["StartLatitude"] != DBNull.Value ? Convert.ToDouble(dr["StartLatitude"]) : null,
                StartLongitude = dr["StartLongitude"] != DBNull.Value ? Convert.ToDouble(dr["StartLongitude"]) : null,
                EndLatitude = dr["EndLatitude"] != DBNull.Value ? Convert.ToDouble(dr["EndLatitude"]) : null,
                EndLongitude = dr["EndLongitude"] != DBNull.Value ? Convert.ToDouble(dr["EndLongitude"]) : null,

                ImageUrl = dr["ImageUrl"]?.ToString(),

                // CreatedDate is timestamp without time zone, which maps directly to DateTime
                CreatedDate = dr["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(dr["CreatedDate"]) : null
            };
        }

        #endregion

        #region Cable Joint Logic

        [HttpGet("cablejoints")]
        public async Task<IActionResult> GetAllCableJoints()
        {
            List<CableJoint> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"proc_GetAllCableJoints\"()", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read()) list.Add(ReadCableJoint(dr));
            return Ok(list);
        }

        [HttpPost("cablejoints")]
        public async Task<IActionResult> InsertCableJoint(CableJoint joint)
        {
            try
            {
                string? imagePath = await SaveImage(joint.ImageBase64, "CableJoint");
                using NpgsqlConnection con = GetConnection();
                // SQL Function has 18 parameters
                string sql = "SELECT public.\"proc_InsertCableJoint\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapCableJointParameters(cmd, joint, imagePath, true);
                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "Cable Joint inserted", path = imagePath });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPut("cablejoints/{id}")]
        public async Task<IActionResult> UpdateCableJoint(int id, CableJoint joint)
        {
            try
            {
                string? imagePath = !string.IsNullOrEmpty(joint.ImageBase64)
                             ? await SaveImage(joint.ImageBase64, "Joint")
                             : joint.ImageUrl;
                using NpgsqlConnection con = GetConnection();
                // Corrected: 18 parameters to match your proc_UpdateCableJoint signature
                string sql = "SELECT public.\"proc_UpdateCableJoint\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);

                // $1 is p_cablejointid
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = id });

                // $2 to $18 are mapped here
                MapCableJointParameters(cmd, joint, imagePath, false);

                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "Cable Joint updated successfully" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        private void MapCableJointParameters(NpgsqlCommand cmd, CableJoint j, string path, bool isInsert)
        {
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)j.LocationName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)j.SubType ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)j.Class ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)j.FeederCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)j.FeederName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)j.Type ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)j.Phase ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)j.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)j.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)j.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)j.Village ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)j.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)j.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)j.SurveyorRemarks ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)j.Latitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)j.Longitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });

            // Only add Timestamp if it's an Insert, as proc_UpdateCableJoint doesn't have p_createddate
            if (isInsert)
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
        }

        private CableJoint ReadCableJoint(NpgsqlDataReader dr)
        {
            return new CableJoint
            {
                CableJointID = Convert.ToInt32(dr["CableJointID"]),
                LocationName = dr["LocationName"]?.ToString(),
                SubType = dr["SubType"]?.ToString(),
                Class = dr["Class"]?.ToString(),
                FeederCode = dr["FeederCode"] as int?,
                FeederName = dr["FeederName"]?.ToString(),
                Type = dr["Type"]?.ToString(),
                Phase = dr["Phase"]?.ToString(),
                Town = dr["Town"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                Latitude = dr["Latitude"] != DBNull.Value ? Convert.ToDouble(dr["Latitude"]) : null,
                Longitude = dr["Longitude"] != DBNull.Value ? Convert.ToDouble(dr["Longitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion

        #region Charging Station Logic

        // ===================== GET ALL =====================
        [HttpGet("chargingstations")]
        public async Task<IActionResult> GetAllChargingStations()
        {
            List<ChargingStation> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"proc_GetAllChargingStations\"()", con);

            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read())
                list.Add(ReadChargingStation(dr));

            return Ok(list);
        }

        // ===================== INSERT =====================
        [HttpPost("chargingstations")]
        public async Task<IActionResult> InsertChargingStation([FromBody] ChargingStation station)
        {
            try
            {
                string? imagePath = await SaveImage(station.ImageBase64, "ChargingStation");
                using NpgsqlConnection con = GetConnection();
                // Insert uses 20 Parameters (19 fields + 1 Timestamp)
                string sql = "SELECT public.\"proc_InsertChargingStation\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20)";

                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapChargingStationParameters(cmd, station, imagePath, true);

                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();

                return Ok(new { message = "Charging Station inserted successfully", path = imagePath });
            }
            catch (Exception ex) { return BadRequest("Insert Error: " + ex.Message); }
        }

        // ===================== UPDATE =====================
        [HttpPut("chargingstations/{id}")]
        public async Task<IActionResult> UpdateChargingStation(int id, [FromBody] ChargingStation station)
        {
            try
            {
                string? imagePath = !string.IsNullOrEmpty(station.ImageBase64)
                                    ? await SaveImage(station.ImageBase64, "ChargingStation")
                                    : station.ImageUrl;

                using NpgsqlConnection con = GetConnection();
                // FIXED: 20 Parameters ($1 is ID + 19 fields from Mapper)
                string sql = "SELECT public.\"proc_UpdateChargingStation\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20)";

                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);

                // $1: p_chargingstationid
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = id });

                // $2 to $20: Mapped Fields
                MapChargingStationParameters(cmd, station, imagePath, false);

                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();

                return Ok(new { message = "Charging Station updated successfully" });
            }
            catch (Exception ex) { return BadRequest("Update Error: " + ex.Message); }
        }

        private void MapChargingStationParameters(NpgsqlCommand cmd, ChargingStation s, string path, bool isInsert)
        {
            // Following proc_UpdateChargingStation order strictly (19 fields)
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.Location ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.SupplyVoltage ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.CapacityKVA ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.Ownership ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.ConsumerNumber ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.Name ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.TransformerCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)s.FeederCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.FeederName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)s.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.Village ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)s.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.SurveyorRemarks ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)s.Latitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)s.Longitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });

            // For Insert, this adds the 20th parameter (CreatedDate)
            // For Update, ID was $1 and these fields were $2-$20, so we skip adding a 21st parameter.
            if (isInsert)
            {
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
            }
        }

        private ChargingStation ReadChargingStation(NpgsqlDataReader dr)
        {
            return new ChargingStation
            {
                ChargingStationID = Convert.ToInt32(dr["ChargingStationID"]),
                Location = dr["Location"]?.ToString(),
                SupplyVoltage = dr["SupplyVoltage"]?.ToString(),
                CapacityKVA = dr["CapacityKVA"]?.ToString(),
                Ownership = dr["Ownership"]?.ToString(),
                ConsumerNumber = dr["ConsumerNumber"]?.ToString(),
                Name = dr["Name"]?.ToString(),
                TransformerCode = dr["TransformerCode"]?.ToString(),
                FeederCode = dr["FeederCode"] as int?,
                FeederName = dr["FeederName"]?.ToString(),
                Town = dr["Town"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                Latitude = dr["Latitude"] != DBNull.Value ? Convert.ToDouble(dr["Latitude"]) : null,
                Longitude = dr["Longitude"] != DBNull.Value ? Convert.ToDouble(dr["Longitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion

        #region CTPT Unit Logic

        [HttpGet("ctptunits")]
        public async Task<IActionResult> GetAllCTPTUnits()
        {
            List<CTPTUnit> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"proc_GetAllCTPTUnits\"()", con);

            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read())
                list.Add(ReadCTPTUnit(dr));

            return Ok(list);
        }

        [HttpPost("ctptunits")]
        public async Task<IActionResult> InsertCTPTUnit([FromBody] CTPTUnit unit)
        {
            try
            {
                string? imagePath = await SaveImage(unit.ImageBase64, "CTPTUnit");
                using NpgsqlConnection con = GetConnection();
                // Insert uses 23 parameters (22 fields + 1 CreatedDate timestamp)
                string sql = "SELECT public.\"proc_InsertCTPTUnit\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23)";

                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapCTPTUnitParameters(cmd, unit, imagePath, true);

                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();

                return Ok(new { message = "CTPT Unit inserted successfully", path = imagePath });
            }
            catch (Exception ex) { return BadRequest("Insert Error: " + ex.Message); }
        }
        [HttpPut("ctptunits/{id}")]
        public async Task<IActionResult> UpdateCTPTUnit(int id, [FromBody] CTPTUnit unit)
        {
            try
            {
                string? imagePath = !string.IsNullOrEmpty(unit.ImageBase64)
                                   ? await SaveImage(unit.ImageBase64, "CTPTUnit")
                                   : unit.ImageUrl;

                using NpgsqlConnection con = GetConnection();
                // EXACTLY 23 parameters to match your SQL function signature
                string sql = "SELECT public.\"proc_UpdateCTPTUnit\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23)";

                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);

                // $1: p_ctptunitid
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = id });

                // This will add $2 through $23 (22 parameters)
                MapCTPTUnitParameters(cmd, unit, imagePath, false);

                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();

                return Ok(new { message = "CTPT Unit updated successfully" });
            }
            catch (Exception ex) { return BadRequest("Update Error: " + ex.Message); }
        }

        private void MapCTPTUnitParameters(NpgsqlCommand cmd, CTPTUnit u, string path, bool isInsert)
        {
            // Total 22 parameters added here
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)u.BorderMeterName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)u.Make ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)u.Type ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)u.CTRatio ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)u.PTRatio ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)u.PoleCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)u.FeederCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)u.FeederName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)u.CreatedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = (object?)u.DateCreated ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)u.ModifiedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = (object?)u.DateModified ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)u.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)u.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)u.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)u.Village ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)u.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)u.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)u.SurveyorRemarks ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)u.Latitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)u.Longitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });

            // CRITICAL: Only add the 23rd parameter for INSERT. 
            // For Update, we already have 1 (ID) + 22 (Mapper) = 23.
            if (isInsert)
            {
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
            }
        }

        private CTPTUnit ReadCTPTUnit(NpgsqlDataReader dr)
        {
            return new CTPTUnit
            {
                CTPTUnitID = Convert.ToInt32(dr["CTPTUnitID"]),
                BorderMeterName = dr["BorderMeterName"]?.ToString(),
                Make = dr["Make"]?.ToString(),
                Type = dr["Type"]?.ToString(),
                CTRatio = dr["CTRatio"]?.ToString(),
                PTRatio = dr["PTRatio"]?.ToString(),
                PoleCode = dr["PoleCode"]?.ToString(),
                FeederCode = dr["FeederCode"] as int?,
                FeederName = dr["FeederName"]?.ToString(),
                CreatedBy = dr["CreatedBy"]?.ToString(),
                DateCreated = dr["DateCreated"] as DateTime?,
                ModifiedBy = dr["ModifiedBy"]?.ToString(),
                DateModified = dr["DateModified"] as DateTime?,
                Town = dr["Town"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                Latitude = dr["Latitude"] != DBNull.Value ? Convert.ToDouble(dr["Latitude"]) : null,
                Longitude = dr["Longitude"] != DBNull.Value ? Convert.ToDouble(dr["Longitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion

        #region Distribution Transformer Logic

        [HttpGet("transformers")]
        public async Task<IActionResult> GetAllTransformers()
        {
            List<DistributionTransformer> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"proc_GetAllDistributionTransformers\"()", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read()) list.Add(ReadTransformer(dr));
            return Ok(list);
        }

        [HttpPost("transformers")]
        public async Task<IActionResult> InsertTransformer(DistributionTransformer dt)
        {
            try
            {
                string? imagePath = await SaveImage(dt.ImageBase64, "Transformer");
                using NpgsqlConnection con = GetConnection();
                // 34 Parameters
                string sql = "SELECT public.\"proc_InsertDistributionTransformer\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29,$30,$31,$32,$33,$34)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapTransformerParameters(cmd, dt, imagePath, true);
                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "Transformer inserted", path = imagePath });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        #region Distribution Transformer Logic

        [HttpPut("transformers/{id}")]
        public async Task<IActionResult> UpdateTransformer(int id, [FromBody] DistributionTransformer dt)
        {
            try
            {
                // Handle image logic
                string? imagePath = !string.IsNullOrEmpty(dt.ImageBase64)
                                   ? await SaveImage(dt.ImageBase64, "Transformer")
                                   : dt.ImageUrl;

                using NpgsqlConnection con = GetConnection();

                // EXACTLY 34 Parameters matching the SQL signature ($1 to $34)
                string sql = "SELECT public.\"proc_UpdateDistributionTransformer\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29,$30,$31,$32,$33,$34)";

                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);

                // $1: p_distributiontransformerid
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = id });

                // $2 to $34: Mapped fields from the object?
                MapTransformerParameters(cmd, dt, imagePath, false);

                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "Transformer updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest("Update Error: " + ex.Message);
            }
        }

        private void MapTransformerParameters(NpgsqlCommand cmd, DistributionTransformer t, string path, bool isInsert)
        {
            // These 33 parameters align with $2-$34 in Update OR $1-$33 in Insert
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.Name ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = int.TryParse(t.DTRCode?.ToString(), out int dtr) ? dtr : DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)t.FeederCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.FeederName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.CapacityKVA ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.HighVoltageSideVolts ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)t.CompletelySelfProtected ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.InsulationType ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.Cooling ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.HTProtection ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)t.LightningProtection ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.LTProtection ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.LowSideVoltage ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.TransformerMounting ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.VectorGroup ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.CustomerClassCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.StarRating ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.Ownership ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.Make ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.SerialNumber ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.HTConsumerNumber ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.Metering ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = int.TryParse(t.NumberOfCircuits?.ToString(), out int noc) ? noc : DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)t.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.Village ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)t.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)t.SurveyorRemarks ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)t.Latitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)t.Longitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });

        
            if (isInsert)
            {
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
            }
        }

        #endregion

        private DistributionTransformer ReadTransformer(NpgsqlDataReader dr)
        {
            return new DistributionTransformer
            {
                DistributionTransformerID = Convert.ToInt32(dr["DistributionTransformerID"]),
                Name = dr["Name"]?.ToString(),
                DTRCode = dr["DTRCode"]?.ToString(),
                FeederCode = dr["FeederCode"] as int?,
                FeederName = dr["FeederName"]?.ToString(),
                CapacityKVA = dr["CapacityKVA"]?.ToString(),
                HighVoltageSideVolts = dr["HighVoltageSideVolts"]?.ToString(),
                CompletelySelfProtected = dr["CompletelySelfProtected"] as bool?,
                InsulationType = dr["InsulationType"]?.ToString(),
                Cooling = dr["Cooling"]?.ToString(),
                HTProtection = dr["HTProtection"]?.ToString(),
                LightningProtection = dr["LightningProtection"] as bool?,
                LTProtection = dr["LTProtection"]?.ToString(),
                LowSideVoltage = dr["LowSideVoltage"]?.ToString(),
                TransformerMounting = dr["TransformerMounting"]?.ToString(),
                VectorGroup = dr["VectorGroup"]?.ToString(),
                CustomerClassCode = dr["CustomerClassCode"]?.ToString(),
                StarRating = dr["StarRating"]?.ToString(),
                Ownership = dr["Ownership"]?.ToString(),
                Make = dr["Make"]?.ToString(),
                SerialNumber = dr["SerialNumber"]?.ToString(),
                HTConsumerNumber = dr["HTConsumerNumber"]?.ToString(),
                Metering = dr["Metering"]?.ToString(),
                NumberOfCircuits = dr["NumberOfCircuits"] as int?,
                Town = dr["Town"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                Latitude = dr["Latitude"] != DBNull.Value ? Convert.ToDouble(dr["Latitude"]) : null,
                Longitude = dr["Longitude"] != DBNull.Value ? Convert.ToDouble(dr["Longitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion

        #region Fault Passage Indicator Logic

        // ===================== GET ALL =====================
        [HttpGet("fpi")]
        public async Task<IActionResult> GetAllFPIs()
        {
            List<FaultPassageIndicator> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"proc_GetAllFaultPassageIndicators\"()", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read())
                list.Add(ReadFPI(dr));

            return Ok(list);
        }

        // ===================== INSERT =====================
        [HttpPost("fpi")]
        public async Task<IActionResult> InsertFPI([FromBody] FaultPassageIndicator fpi)
        {
            try
            {
                string? imagePath = await SaveImage(fpi.ImageBase64, "FPI");
                using NpgsqlConnection con = GetConnection();
                // 25 Parameters ($1 to $25)
                string sql = "SELECT public.\"proc_InsertFaultPassageIndicator\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapFPIParameters(cmd, fpi, imagePath, true);

                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "FPI inserted successfully", path = imagePath });
            }
            catch (Exception ex) { return BadRequest("Insert Error: " + ex.Message); }
        }

        // ===================== UPDATE =====================
        [HttpPut("fpi/{id}")]
        public async Task<IActionResult> UpdateFPI(int id, [FromBody] FaultPassageIndicator fpi)
        {
            try
            {
                string? imagePath = !string.IsNullOrEmpty(fpi.ImageBase64)
                                   ? await SaveImage(fpi.ImageBase64, "FPI")
                                   : fpi.ImageUrl;

                using NpgsqlConnection con = GetConnection();
                // 25 Parameters ($1 is ID, $2-$25 are fields)
                string sql = "SELECT public.\"proc_UpdateFaultPassageIndicator\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);

                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = id });
                MapFPIParameters(cmd, fpi, imagePath, false);

                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "FPI updated successfully" });
            }
            catch (Exception ex) { return BadRequest("Update Error: " + ex.Message); }
        }

        private static void MapFPIParameters(NpgsqlCommand cmd, FaultPassageIndicator f, string path, bool isInsert)
        {
            // Helper to strip non-digits and convert string to int
            Func<string?, int?> toInt = (val) => {
                if (string.IsNullOrWhiteSpace(val)) return null;
                string s = new string(val.Where(char.IsDigit).ToArray());
                return int.TryParse(s, out int res) ? res : null;
            };

            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.Name ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.InstalledLocation ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)f.FeederCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.FeederName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)f.Directional ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.IndicatorType ?? DBNull.Value });
            // Use this if VoltageKV is now short? in your model
            // CORRECT for string
            cmd.Parameters.Add(new NpgsqlParameter
            {
                NpgsqlDbType = NpgsqlDbType.Varchar,
                Value = (object?)f.VoltageKV ?? DBNull.Value
            }); 
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)toInt(f.NormalRatedCurrent) ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.Phase ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)toInt(f.CurrentLimit) ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)f.Communicable ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)f.RemoteResettable ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.Make ?? DBNull.Value });

            // FIXED: Convert bool? to string to match SQL "character varying"
            cmd.Parameters.Add(new NpgsqlParameter
            {
                NpgsqlDbType = NpgsqlDbType.Varchar,
                Value = (object?)f.SerialNumber ?? DBNull.Value
            });

            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)f.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.Village ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)f.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.SurveyorRemarks ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)f.Latitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)f.Longitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });

            if (isInsert) cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
        }

        private FaultPassageIndicator ReadFPI(NpgsqlDataReader dr)
        {
            return new FaultPassageIndicator
            {
                FPIID = Convert.ToInt32(dr["FPIID"]),
                Name = dr["Name"]?.ToString(),
                InstalledLocation = dr["InstalledLocation"]?.ToString(),
                FeederCode = dr["FeederCode"] as int?,
                FeederName = dr["FeederName"]?.ToString(),
                Directional = dr["Directional"] as bool?,
                IndicatorType = dr["IndicatorType"]?.ToString(),
                VoltageKV = dr["VoltageKV"] == DBNull.Value ? null : dr["VoltageKV"].ToString(),
                NormalRatedCurrent = dr["NormalRatedCurrent"]?.ToString(),
                Phase = dr["Phase"]?.ToString(),
                CurrentLimit = dr["CurrentLimit"]?.ToString(),
                Communicable = dr["Communicable"] as bool?,
                RemoteResettable = dr["RemoteResettable"] as bool?,
                Make = dr["Make"]?.ToString(),

                // FIXED: Convert the stored string ("True"/"False") back to bool?
                SerialNumber = dr["SerialNumber"] == DBNull.Value ? null : dr["SerialNumber"].ToString(),
                Town = dr["Town"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                Latitude = dr["Latitude"] != DBNull.Value ? Convert.ToDouble(dr["Latitude"]) : null,
                Longitude = dr["Longitude"] != DBNull.Value ? Convert.ToDouble(dr["Longitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion

        #region Fuse Logic

        // ===================== GET ALL =====================
        [HttpGet("fuses")]
        public async Task<IActionResult> GetAllFuses()
        {
            List<Fuse> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"proc_GetAllFuses\"()", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read()) list.Add(ReadFuse(dr));
            return Ok(list);
        }

        // ===================== INSERT =====================
        [HttpPost("fuses")]
        public async Task<IActionResult> InsertFuse([FromBody] Fuse fuse)
        {
            try
            {
                string imagePath = await SaveImage(fuse.ImageBase64, "Fuse");
                using NpgsqlConnection con = GetConnection();
                // Exact 20 parameters ($1 to $20)
                string sql = "SELECT public.\"proc_InsertFuse\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapFuseParameters(cmd, fuse, imagePath, true);
                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "Fuse inserted successfully", path = imagePath });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // ===================== UPDATE =====================
        [HttpPut("fuses/{id}")]
        public async Task<IActionResult> UpdateFuse(int id, [FromBody] Fuse fuse)
        {
            try
            {
                string? imagePath = !string.IsNullOrEmpty(fuse.ImageBase64)
                                   ? await SaveImage(fuse.ImageBase64, "Fuse")
                                   : fuse.ImageUrl;

                using NpgsqlConnection con = GetConnection();
                // Exact 20 parameters to match proc_UpdateFuse ($1 is ID, $2-$20 are fields)
                string sql = "SELECT public.\"proc_UpdateFuse\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20)";

                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);

                // $1: p_fuseid
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = id });

                // $2 to $20: Mapped Fields (19 parameters)
                MapFuseParameters(cmd, fuse, imagePath, false);

                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "Fuse updated successfully" });
            }
            catch (Exception ex) { return BadRequest("Update Error: " + ex.Message); }
        }

        private static void MapFuseParameters(NpgsqlCommand cmd, Fuse f, string path, bool isInsert)
        {
            // These 19 parameters are common to both Insert and Update
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.InstalledLocation ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.LocationName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.PoleCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.DTRCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.DTRName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.VoltageKV ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.Phase ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.PresentPosition ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.Purpose ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)f.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.Village ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)f.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)f.SurveyorRemarks ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)f.Latitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)f.Longitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });

            // CRITICAL: proc_UpdateFuse only takes 20 parameters. 
            // ID (1) + Above Fields (19) = 20. Do NOT add CreatedDate for Update.
            if (isInsert)
            {
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
            }
        }

        private Fuse ReadFuse(NpgsqlDataReader dr)
        {
            return new Fuse
            {
                FuseID = Convert.ToInt32(dr["FuseID"]),
                InstalledLocation = dr["InstalledLocation"]?.ToString(),
                LocationName = dr["LocationName"]?.ToString(),
                PoleCode = dr["PoleCode"]?.ToString(),
                DTRCode = dr["DTRCode"]?.ToString(),
                DTRName = dr["DTRName"]?.ToString(),
                VoltageKV = dr["VoltageKV"] == DBNull.Value ? null : dr["VoltageKV"].ToString(),
                Phase = dr["Phase"]?.ToString(),
                PresentPosition = dr["PresentPosition"]?.ToString(),
                Purpose = dr["Purpose"]?.ToString(),
                Town = dr["Town"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                Latitude = dr["Latitude"] != DBNull.Value ? Convert.ToDouble(dr["Latitude"]) : null,
                Longitude = dr["Longitude"] != DBNull.Value ? Convert.ToDouble(dr["Longitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion

        #region Generation Point Logic

        // ===================== GET ALL =====================
        [HttpGet("generationpoints")]
        public async Task<IActionResult> GetAllGenerationPoints()
        {
            List<GenerationPoint> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"proc_GetAllGenerationPoints\"()", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read()) list.Add(ReadGenerationPoint(dr));
            return Ok(list);
        }

        // ===================== INSERT =====================
        [HttpPost("generationpoints")]
        public async Task<IActionResult> InsertGenerationPoint([FromBody] GenerationPoint gp)
        {
            try
            {
                string? imagePath = await SaveImage(gp.ImageBase64, "GP");
                using NpgsqlConnection con = GetConnection();
                // Insert expects 19 Parameters (18 fields + 1 CreatedDate)
                string sql = "SELECT public.\"proc_InsertGenerationPoint\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapGenerationPointParameters(cmd, gp, imagePath, true);
                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "Generation Point inserted successfully", path = imagePath });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // ===================== UPDATE =====================
        [HttpPut("generationpoints/{id}")]
        public async Task<IActionResult> UpdateGenerationPoint(int id, [FromBody] GenerationPoint gp)
        {
            try
            {
                string? imagePath = !string.IsNullOrEmpty(gp.ImageBase64)
                                   ? await SaveImage(gp.ImageBase64, "GP")
                                   : gp.ImageUrl;

                using NpgsqlConnection con = GetConnection();
                // Update expects 19 Parameters ($1 is ID, $2-$19 are fields)
                string sql = "SELECT public.\"proc_UpdateGenerationPoint\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19)";

                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);

                // $1: p_generationpointid
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = id });

                // $2 to $19: Mapped Fields (18 parameters)
                MapGenerationPointParameters(cmd, gp, imagePath, false);

                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "Generation Point updated successfully" });
            }
            catch (Exception ex) { return BadRequest("Update Error: " + ex.Message); }
        }

        private void MapGenerationPointParameters(NpgsqlCommand cmd, GenerationPoint gp, string path, bool isInsert)
        {
            // The following 18 parameters are shared between Insert and Update
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)gp.Type ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)gp.ConsumerNumber ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)gp.Name ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = int.TryParse(gp.DTRCode, out int dtr) ? dtr : DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)gp.FeederCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)gp.FeederName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)gp.GenerationType ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)gp.InjectionPoleCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)gp.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)gp.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)gp.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)gp.Village ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)gp.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)gp.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)gp.SurveyorRemarks ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)gp.Latitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)gp.Longitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });

            // Parameter #19:
            // In INSERT: This is p_createddate.
            // In UPDATE: Total 19 is already met (ID + 18 fields).
            if (isInsert)
            {
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
            }
        }

        private GenerationPoint ReadGenerationPoint(NpgsqlDataReader dr)
        {
            return new GenerationPoint
            {
                GenerationPointID = Convert.ToInt32(dr["GenerationPointID"]),
                Type = dr["Type"]?.ToString(),
                ConsumerNumber = dr["ConsumerNumber"]?.ToString(),
                Name = dr["Name"]?.ToString(),
                DTRCode = dr["DTRCode"]?.ToString(),
                FeederCode = dr["FeederCode"] as int?,
                FeederName = dr["FeederName"]?.ToString(),
                GenerationType = dr["GenerationType"]?.ToString(),
                InjectionPoleCode = dr["InjectionPoleCode"]?.ToString(),
                Town = dr["Town"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                Latitude = dr["Latitude"] != DBNull.Value ? Convert.ToDouble(dr["Latitude"]) : null,
                Longitude = dr["Longitude"] != DBNull.Value ? Convert.ToDouble(dr["Longitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion


        #region HT Cable Logic

        [HttpGet("htcables")]
        public async Task<IActionResult> GetAllHTCables()
        {
            List<HTCable> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"proc_GetAllHTCables\"()", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read()) list.Add(ReadHTCable(dr));
            return Ok(list);
        }

        [HttpPost("htcables")]
        public async Task<IActionResult> InsertHTCable([FromBody] HTCable cable)
        {
            try
            {
                string imagePath = await SaveImage(cable.ImageBase64, "HTCable");
                using NpgsqlConnection con = GetConnection();
                // 30 parameters for Insert
                string sql = "SELECT public.\"proc_InsertHTCable\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29,$30)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapHTCableParameters(cmd, cable, imagePath, true);
                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "HT Cable inserted successfully", path = imagePath });
            }
            catch (Exception ex) { return BadRequest("Insert Error: " + ex.Message); }
        }

        [HttpPut("htcables/{id}")]
        public async Task<IActionResult> UpdateHTCable(int id, [FromBody] HTCable cable)
        {
            try
            {
                string? imagePath = !string.IsNullOrEmpty(cable.ImageBase64)
                                    ? await SaveImage(cable.ImageBase64, "HTCable")
                                    : cable.ImageUrl;

                using NpgsqlConnection con = GetConnection();
                // 30 parameters for Update ($1 is ID, others follow)
                string sql = "SELECT public.\"proc_UpdateHTCable\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29,$30)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);

                // $1: p_htcableid
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = id });

                // $2 to $30 mapped here
                MapHTCableParameters(cmd, cable, imagePath, false);

                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "HT Cable updated successfully" });
            }
            catch (Exception ex) { return BadRequest("Update Error: " + ex.Message); }
        }

        private void MapHTCableParameters(NpgsqlCommand cmd, HTCable c, string path, bool isInsert)
        {
            // Mapping 29 fields (to be used by Insert as $1-$29 or Update as $2-$30)
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.SubType ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)c.FeederCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.FeederName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.Laying ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Smallint, Value = (object?)c.VoltageKV ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)c.NumberOfCores ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.InsulationType ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.TracingStatus ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.ConductorMaterial ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.NumberOfCircuits ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.CableSize ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)c.IsActive ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)c.Armoured ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)c.RatedCurrent ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.CableType ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)c.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.Village ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)c.WorkOrderID ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)c.ShapeLength ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)c.StartLatitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)c.StartLongitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)c.EndLatitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)c.EndLongitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)c.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.SurveyorRemarks ?? DBNull.Value });

            // Parameter #30: CreatedDate logic
            if (isInsert)
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
            else
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = (object?)c.CreatedDate ?? DBNull.Value });
        }

        private HTCable ReadHTCable(NpgsqlDataReader dr)
        {
            return new HTCable
            {
                HTCableID = Convert.ToInt32(dr["HTCableID"]),
                SubType = dr["SubType"]?.ToString(),
                FeederCode = dr["FeederCode"] as int?,
                FeederName = dr["FeederName"]?.ToString(),
                Laying = dr["Laying"]?.ToString(),
                // Option 1: Using a ternary operator
                VoltageKV = dr["VoltageKV"] == DBNull.Value ? null : dr["VoltageKV"].ToString(),
                NumberOfCores = dr["NumberOfCores"] as int?,
                InsulationType = dr["InsulationType"]?.ToString(),
                TracingStatus = dr["TracingStatus"]?.ToString(),
                ConductorMaterial = dr["ConductorMaterial"]?.ToString(),
                NumberOfCircuits = dr["NumberOfCircuits"]?.ToString(),
                CableSize = dr["CableSize"]?.ToString(),
                IsActive = dr["IsActive"] as bool?,
                Armoured = dr["Armoured"] as bool?,
                RatedCurrent = dr["RatedCurrent"] as int?,
                CableType = dr["CableType"]?.ToString(),
                Town = dr["Town"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                WorkOrderID = dr["WorkOrderID"] as int?,
                ShapeLength = dr["ShapeLength"] != DBNull.Value ? Convert.ToDouble(dr["ShapeLength"]) : null,
                StartLatitude = dr["startLatitude"] != DBNull.Value ? Convert.ToDouble(dr["startLatitude"]) : null,
                StartLongitude = dr["startLongitude"] != DBNull.Value ? Convert.ToDouble(dr["startLongitude"]) : null,
                EndLatitude = dr["endLatitude"] != DBNull.Value ? Convert.ToDouble(dr["endLatitude"]) : null,
                EndLongitude = dr["endLongitude"] != DBNull.Value ? Convert.ToDouble(dr["endLongitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion


        #region HT Line Logic

        // ===================== GET ALL =====================
        [HttpGet("htlines")]
        public async Task<IActionResult> GetAllHTLines()
        {
            List<HTLine> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"proc_GetAllHTLines\"()", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read()) list.Add(ReadHTLine(dr));
            return Ok(list);
        }

        // ===================== INSERT =====================
        [HttpPost("htlines")]
        public async Task<IActionResult> InsertHTLine([FromBody] HTLine line)
        {
            try
            {
                string imagePath = await SaveImage(line.ImageBase64, "HTLine");
                using NpgsqlConnection con = GetConnection();
                // Insert expects 28 parameters (27 fields + 1 createddate)
                string sql = "SELECT public.\"proc_InsertHTLine\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapHTLineParameters(cmd, line, imagePath, true);
                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "HT Line inserted successfully", path = imagePath });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // ===================== UPDATE =====================
        [HttpPut("htlines/{id}")]
        public async Task<IActionResult> UpdateHTLine(int id, [FromBody] HTLine line)
        {
            try
            {
                string? imagePath = !string.IsNullOrEmpty(line.ImageBase64)
                                   ? await SaveImage(line.ImageBase64, "HTLine")
                                   : line.ImageUrl;

                using NpgsqlConnection con = GetConnection();
                // Update expects 28 parameters ($1 is p_htlineid, $2-$28 are the fields)
                string sql = "SELECT public.\"proc_UpdateHTLine\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28)";

                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);

                // $1: p_htlineid
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = id });

                // $2 to $28: 27 fields from the mapper
                MapHTLineParameters(cmd, line, imagePath, false);

                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "HT Line updated successfully" });
            }
            catch (Exception ex) { return BadRequest("Update Error: " + ex.Message); }
        }

        

        

        private void MapHTLineParameters(NpgsqlCommand cmd, HTLine l, string path, bool isInsert)
        {
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)l.FeederCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.FeederName ?? DBNull.Value });

            // FIX 1: Explicitly treat VoltageKV as Varchar so "11KV" can be sent to PostgreSQL
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.VoltageKV ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.PreviousPoleCode?.ToString() ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.NextPoleCode?.ToString() ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.TracingStatus ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.TypeOfSupport ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.Configuration ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.ConductorMaterial ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.ConductorCovering ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.ConductorType ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.ConductorSize ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)l.IsABC ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)l.RatedCurrent ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.OverheadHeight ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.Village ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)l.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)l.StartLatitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)l.StartLongitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)l.EndLatitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)l.EndLongitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)l.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.SurveyorRemarks ?? DBNull.Value });

            if (isInsert)
            {
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
            }
        }

        private HTLine ReadHTLine(NpgsqlDataReader dr)
        {
            return new HTLine
            {
                HTLineID = Convert.ToInt32(dr["HTLineID"]),
                FeederCode = dr["FeederCode"] as int?,
                FeederName = dr["FeederName"]?.ToString(),

                // FIX 2: Removed Convert.ToInt16. This now safely reads "11KV" as a string.
                VoltageKV = dr["VoltageKV"] == DBNull.Value ? null : dr["VoltageKV"].ToString(),

                PreviousPoleCode = dr["PreviousPoleCode"] as int?,
                NextPoleCode = dr["NextPoleCode"] as int?,
                TracingStatus = dr["TracingStatus"]?.ToString(),
                TypeOfSupport = dr["TypeOfSupport"]?.ToString(),
                Configuration = dr["Configuration"]?.ToString(),
                ConductorMaterial = dr["ConductorMaterial"]?.ToString(),
                ConductorCovering = dr["ConductorCovering"]?.ToString(),
                ConductorType = dr["ConductorType"]?.ToString(),
                ConductorSize = dr["ConductorSize"]?.ToString(),
                IsABC = dr["IsABC"] as bool?,
                RatedCurrent = dr["RatedCurrent"] as int?,
                OverheadHeight = dr["OverheadHeight"]?.ToString(),
                Town = dr["Town"]?.ToString(),
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                StartLatitude = dr["startLatitude"] != DBNull.Value ? Convert.ToDouble(dr["startLatitude"]) : null,
                StartLongitude = dr["startLongitude"] != DBNull.Value ? Convert.ToDouble(dr["startLongitude"]) : null,
                EndLatitude = dr["endLatitude"] != DBNull.Value ? Convert.ToDouble(dr["endLatitude"]) : null,
                EndLongitude = dr["endLongitude"] != DBNull.Value ? Convert.ToDouble(dr["endLongitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion

   

        #region Lightning Arrestor Logic

        [HttpGet("lightningarrestors")]
        public async Task<IActionResult> GetAllLightningArrestors()
        {
            List<LightningArrestor> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"proc_GetAllLightningArrestors\"()", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read()) list.Add(ReadLightningArrestor(dr));
            return Ok(list);
        }

        [HttpPost("lightningarrestors")]
        public async Task<IActionResult> InsertLightningArrestor(LightningArrestor arrestor)
        {
            try
            {
                string? imagePath = await SaveImage(arrestor.ImageBase64, "LA");
                using NpgsqlConnection con = GetConnection();
                // 22 Parameters ($1 to $22)
                string sql = "SELECT public.\"proc_InsertLightningArrestor\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapLAParameters(cmd, arrestor, imagePath, true);
                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "Lightning Arrestor inserted successfully", path = imagePath });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        private void MapLAParameters(NpgsqlCommand cmd, LightningArrestor a, string path, bool isInsert)
        {
           
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.InstalledLocation ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.LocationName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)a.FeederCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.FeederName ?? DBNull.Value });

            
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = int.TryParse(a.DTRCode, out int dtr) ? dtr : DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.DTRName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.VoltageKV ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.Make ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.Type ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.DischargeCurrent ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.Phase ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)a.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.Village ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)a.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.SurveyorRemarks ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)a.Latitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)a.Longitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });

         
            if (isInsert)
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
            else
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DBNull.Value });
        }
        private LightningArrestor ReadLightningArrestor(NpgsqlDataReader dr)
        {
            return new LightningArrestor
            {
                LightningArrestorID = Convert.ToInt32(dr["LightningArrestorID"]),
                InstalledLocation = dr["InstalledLocation"]?.ToString(),
                LocationName = dr["LocationName"]?.ToString(),
                FeederCode = dr["FeederCode"] as int?,
                FeederName = dr["FeederName"]?.ToString(),
                DTRCode = dr["DTRCode"]?.ToString(),
                DTRName = dr["DTRName"]?.ToString(),
                VoltageKV = dr["VoltageKV"] == DBNull.Value ? null : dr["VoltageKV"].ToString(),
                Make = dr["Make"]?.ToString(),
                Type = dr["Type"]?.ToString(),
                DischargeCurrent = dr["DischargeCurrent"]?.ToString(),
                Phase = dr["Phase"]?.ToString(),
                Town = dr["Town"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                Latitude = dr["Latitude"] != DBNull.Value ? Convert.ToDouble(dr["Latitude"]) : null,
                Longitude = dr["Longitude"] != DBNull.Value ? Convert.ToDouble(dr["Longitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion

        #region LT Cable Logic

        [HttpGet("ltcables")]
        public async Task<IActionResult> GetAllLTCables()
        {
            List<LTCable> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"proc_GetAllLTCables\"()", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read()) list.Add(ReadLTCable(dr));
            return Ok(list);
        }

        [HttpPost("ltcables")]
        public async Task<IActionResult> InsertLTCable(LTCable cable)
        {
            try
            {
                string? imagePath = await SaveImage(cable.ImageBase64, "LTCable");
                using NpgsqlConnection con = GetConnection();
                // 27 Parameters strictly matching your SQL signature
                string sql = "SELECT public.\"proc_InsertLTCable\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapLTCableParameters(cmd, cable, imagePath, true);
                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "LT Cable inserted successfully", path = imagePath });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        private void MapLTCableParameters(NpgsqlCommand cmd, LTCable c, string path, bool isInsert)
        {
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.SubType ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)c.DTRCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.CircuitName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.Phase ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.VoltageKV ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)c.NumberOfCore ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.InsulationType ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.ConductorMaterial ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.NumberOfCircuits ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.CableSize ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)c.Armoured ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)c.RatedCurrent ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)c.TracingStatus ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.CableType ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)c.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.Village ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)c.StartLatitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)c.StartLongitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)c.EndLatitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)c.EndLongitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)c.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.SurveyorRemarks ?? DBNull.Value });

            if (isInsert)
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
            else
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = (object?)c.CreatedDate ?? DBNull.Value });
        }

        private LTCable ReadLTCable(NpgsqlDataReader dr)
        {
            return new LTCable
            {
                LTCableID = Convert.ToInt32(dr["LTCableID"]),
                SubType = dr["SubType"]?.ToString(),
                DTRCode = dr["DTRCode"]as int?,
                CircuitName = dr["CircuitName"]?.ToString(),
                Phase = dr["Phase"]?.ToString(),
                VoltageKV = dr["VoltageKV"] == DBNull.Value ? null : dr["VoltageKV"].ToString(),

                // CORRECTED: Read from Integer and convert back to Boolean for the C# Model
                NumberOfCore = dr["NumberOfCore"] != DBNull.Value ? Convert.ToInt32(dr["NumberOfCore"]) : null,

                InsulationType = dr["InsulationType"]?.ToString(),
                ConductorMaterial = dr["ConductorMaterial"]?.ToString(),
                NumberOfCircuits = dr["NumberOfCircuits"]?.ToString(),
                CableSize = dr["CableSize"]?.ToString(),
                Armoured = dr["Armoured"] as bool?,
                RatedCurrent = dr["RatedCurrent"] as int?,
                TracingStatus = dr["TracingStatus"] as bool?,
                CableType = dr["CableType"]?.ToString(),
                Town = dr["Town"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                StartLatitude = dr["startLatitude"] != DBNull.Value ? Convert.ToDouble(dr["startLatitude"]) : null,
                StartLongitude = dr["startLongitude"] != DBNull.Value ? Convert.ToDouble(dr["startLongitude"]) : null,
                EndLatitude = dr["endLatitude"] != DBNull.Value ? Convert.ToDouble(dr["endLatitude"]) : null,
                EndLongitude = dr["endLongitude"] != DBNull.Value ? Convert.ToDouble(dr["endLongitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion

        #region LT Line Logic

        [HttpGet("ltlines")]
        public async Task<IActionResult> GetAllLTLines()
        {
            List<LTLine> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"proc_GetAllLTLines\"()", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read()) list.Add(ReadLTLine(dr));
            return Ok(list);
        }

        [HttpPost("ltlines")]
        public async Task<IActionResult> InsertLTLine(LTLine line)
        {
            try
            {
                string? imagePath = await SaveImage(line.ImageBase64, "LTLine");
                using NpgsqlConnection con = GetConnection();
                // 32 Parameters ($1 to $32) matching your SQL signature
                string sql = "SELECT public.\"proc_InsertLTLine\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29,$30,$31,$32)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapLTLineParameters(cmd, line, imagePath, true);
                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "LT Line inserted successfully", path = imagePath });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        private void MapLTLineParameters(NpgsqlCommand cmd, LTLine l, string path, bool isInsert)
        {
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)l.FeederCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.FeederName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = int.TryParse(l.DTRCode, out int dtr) ? dtr : DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.DTRName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.CircuitName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)l.PreviousPoleCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)l.NextPoleCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.Phase ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.VoltageKV ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)l.NumberOfWires ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)l.TracingStatus ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.TypeOfSupport ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.Configuration ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.ConductorMaterial ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.ConductorType ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.ConductorSize ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)l.RatedCurrent ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.Impedance ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.Resistance ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)l.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.Village ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)l.StartLatitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)l.StartLongitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)l.EndLatitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)l.EndLongitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)l.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)l.SurveyorRemarks ?? DBNull.Value });

            if (isInsert)
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
            else
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = (object?)l.CreatedDate ?? DBNull.Value });
        }

        private LTLine ReadLTLine(NpgsqlDataReader dr)
        {
            return new LTLine
            {
                LTLineID = Convert.ToInt32(dr["LTLineID"]),
                FeederCode = dr["FeederCode"] as int?,
                FeederName = dr["FeederName"]?.ToString(),
                DTRCode = dr["DTRCode"]?.ToString(),
                DTRName = dr["DTRName"]?.ToString(),
                CircuitName = dr["CircuitName"]?.ToString(),
                PreviousPoleCode = dr["PreviousPoleCode"] as int?,
                NextPoleCode = dr["NextPoleCode"] as int?,
                Phase = dr["Phase"]?.ToString(),
                VoltageKV = dr["VoltageKV"] == DBNull.Value ? null : dr["VoltageKV"].ToString(),
                NumberOfWires = dr["NumberOfWires"] as int?,
                TracingStatus = dr["TracingStatus"] as bool?,
                TypeOfSupport = dr["TypeOfSupport"]?.ToString(),
                Configuration = dr["Configuration"]?.ToString(),
                ConductorMaterial = dr["ConductorMaterial"]?.ToString(),
                ConductorType = dr["ConductorType"]?.ToString(),
                ConductorSize = dr["ConductorSize"]?.ToString(),
                RatedCurrent = dr["RatedCurrent"] as int?,
                Impedance = dr["Impedance"]?.ToString(),
                Resistance = dr["Resistance"]?.ToString(),
                Town = dr["Town"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                StartLatitude = dr["startLatitude"] != DBNull.Value ? Convert.ToDouble(dr["startLatitude"]) : null,
                StartLongitude = dr["startLongitude"] != DBNull.Value ? Convert.ToDouble(dr["startLongitude"]) : null,
                EndLatitude = dr["endLatitude"] != DBNull.Value ? Convert.ToDouble(dr["endLatitude"]) : null,
                EndLongitude = dr["endLongitude"] != DBNull.Value ? Convert.ToDouble(dr["endLongitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion

        #region Meter Logic

        [HttpGet("meters")]
        public async Task<IActionResult> GetAllMeters()
        {
            List<Meter> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"Meter\"", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read()) list.Add(ReadMeter(dr));
            return Ok(list);
        }

        [HttpPost("meters")]
        public async Task<IActionResult> InsertMeter(Meter meter)
        {
            try
            {
                string? imagePath = await SaveImage(meter.ImageBase64, "Meter");
                using NpgsqlConnection con = GetConnection();
                // 32 Parameters ($1 to $32)
                string sql = "SELECT public.\"proc_InsertMeter\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29,$30,$31,$32)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapMeterParameters(cmd, meter, imagePath, true);
                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "Meter inserted successfully", path = imagePath });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        private void MapMeterParameters(NpgsqlCommand cmd, Meter m, string path, bool isInsert)
        {
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.MeterInstallLocation ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.LocationName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)m.FeederCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.FeederName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.FromDivision ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.ToDivision ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.SubType ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.MeterCategory ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.Type ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.VoltageKV ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.Phase ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.SerialNumber ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.Make ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.CTRatio ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.PTRatio ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.DialFactor ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.MeterProtocol ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.CommunicationProtocol ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.Port ?? DBNull.Value });

            // Geographic/Location Fields
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)m.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.Village ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.DTRCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)m.WorkOrderID ?? DBNull.Value });

            // Survey Metadata
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)m.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)m.SurveyorRemarks ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)m.Latitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)m.Longitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });

            if (isInsert)
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
            else
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = (object?)m.CreatedDate ?? DBNull.Value });
        }

        private Meter ReadMeter(NpgsqlDataReader dr)
        {
            return new Meter
            {
                MeterID = Convert.ToInt32(dr["MeterID"]),
                MeterInstallLocation = dr["MeterInstallLocation"]?.ToString(),
                LocationName = dr["LocationName"]?.ToString(),
                FeederCode = dr["FeederCode"] as int?,
                FeederName = dr["FeederName"]?.ToString(),
                FromDivision = dr["FromDivision"]?.ToString(),
                ToDivision = dr["ToDivision"]?.ToString(),
                SubType = dr["SubType"]?.ToString(),
                MeterCategory = dr["MeterCategory"]?.ToString(),
                Type = dr["Type"]?.ToString(),
                VoltageKV = dr["VoltageKV"] == DBNull.Value ? null : dr["VoltageKV"].ToString(),
                Phase = dr["Phase"]?.ToString(),
                SerialNumber = dr["SerialNumber"]?.ToString(),
                Make = dr["Make"]?.ToString(),
                CTRatio = dr["CTRatio"]?.ToString(),
                PTRatio = dr["PTRatio"]?.ToString(),
                DialFactor = dr["DialFactor"]?.ToString(),
                MeterProtocol = dr["MeterProtocol"]?.ToString(),
                CommunicationProtocol = dr["CommunicationProtocol"]?.ToString(),
                Port = dr["Port"]?.ToString(),
                Town = dr["Town"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                DTRCode = dr["DTRCode"]?.ToString(),
                WorkOrderID = dr["WorkOrderID"] as int?,
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                Latitude = dr["Latitude"] != DBNull.Value ? Convert.ToDouble(dr["Latitude"]) : null,
                Longitude = dr["Longitude"] != DBNull.Value ? Convert.ToDouble(dr["Longitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion

        #region Pillar Logic

        // ===================== GET ALL =====================
        [HttpGet("pillars")]
        public async Task<IActionResult> GetAllPillars()
        {
            List<Pillar> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"Pillar\"", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read()) list.Add(ReadPillar(dr));
            return Ok(list);
        }

        // ===================== GET BY ID =====================
        [HttpGet("pillars/{id}")]
        public async Task<IActionResult> GetPillarById(int id)
        {
            using NpgsqlConnection con = GetConnection();
            // Use a parameterized query to prevent SQL injection
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"Pillar\" WHERE \"PillarID\" = $1", con);
            cmd.Parameters.AddWithValue(id);

            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                return Ok(ReadPillar(dr));
            }

            return NotFound(new { message = $"Pillar with ID {id} not found." });
        }

        // ===================== INSERT =====================
        [HttpPost("pillars")]
        public async Task<IActionResult> InsertPillar([FromBody] Pillar pillar)
        {
            try
            {
                string? imagePath = await SaveImage(pillar.ImageBase64, "Pillar");
                using NpgsqlConnection con = GetConnection();
                string sql = "SELECT public.\"proc_InsertPillar\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapPillarParameters(cmd, pillar, imagePath, true);
                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "Pillar inserted successfully", path = imagePath });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        private void MapPillarParameters(NpgsqlCommand cmd, Pillar p, string path, bool isInsert)
        {
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)p.Name ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)p.SubType ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)p.Mounting ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)p.PoleCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)p.DTRCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)p.FeederCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)p.FeederName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)p.NoOfConnection ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)p.NumberOfCircuits ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)p.VoltageKV ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)p.UtilityOwnedPillar ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)p.Make ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)p.SerialNumber ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)p.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)p.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)p.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)p.Village ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)p.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)p.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)p.SurveyorRemarks ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)p.Latitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)p.Longitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });

            if (isInsert)
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
            else
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = (object?)p.CreatedDate ?? DBNull.Value });
        }

        private Pillar ReadPillar(NpgsqlDataReader dr)
        {
            return new Pillar
            {
                PillarID = Convert.ToInt32(dr["PillarID"]),
                Name = dr["Name"]?.ToString(),
                SubType = dr["SubType"]?.ToString(),
                Mounting = dr["Mounting"]?.ToString(),
                PoleCode = dr["PoleCode"]?.ToString(),
                DTRCode = dr["DTRCode"] as int?,
                FeederCode = dr["FeederCode"] as int?,
                FeederName = dr["FeederName"]?.ToString(),
                NoOfConnection = dr["NoOfConnection"] as int?,
                NumberOfCircuits = dr["NumberOfCircuits"] as int?,
                VoltageKV = dr["VoltageKV"] == DBNull.Value ? null : dr["VoltageKV"].ToString(),
                UtilityOwnedPillar = dr["UtilityOwnedPillar"] as bool?,
                Make = dr["Make"]?.ToString(),
                SerialNumber = dr["SerialNumber"]?.ToString(),
                Town = dr["Town"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                Latitude = dr["Latitude"] != DBNull.Value ? Convert.ToDouble(dr["Latitude"]) : null,
                Longitude = dr["Longitude"] != DBNull.Value ? Convert.ToDouble(dr["Longitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion

        #region Ring Main Unit Logic

        [HttpGet("rmus")]
        public async Task<IActionResult> GetAllRMUs()
        {
            List<RingMainUnit> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"RingMainUnit\"", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read()) list.Add(ReadRingMainUnit(dr));
            return Ok(list);
        }

        [HttpPost("rmus")]
        public async Task<IActionResult> InsertRMU(RingMainUnit rmu)
        {
            try
            {
                string? imagePath = await SaveImage(rmu.ImageBase64, "RMU");
                using NpgsqlConnection con = GetConnection();
                // 41 Parameters ($1 to $41)
                string sql = "SELECT public.\"proc_InsertRingMainUnit\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29,$30,$31,$32,$33,$34,$35,$36,$37,$38,$39,$40,$41)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapRMUParameters(cmd, rmu, imagePath, true);
                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "Ring Main Unit inserted successfully", path = imagePath });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        private void MapRMUParameters(NpgsqlCommand cmd, RingMainUnit r, string path, bool isInsert)
        {
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.Name ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.Voltage ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.RMULocationName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.RMULocationCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)r.NumberOfRMUs ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.RMUUnitID ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.RMUSerialNumber ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.RMUType ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)r.DTRCode1 ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)r.DTRCode2 ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)r.DTRCode3 ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)r.DTRCode4 ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)r.DTRCode5 ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.NormalPositionC1_LBS ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.NormalPositionC2_LBS ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.NormalPositionC3_LBS ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.NormalPositionC4_LBS ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.NormalPositionC5_LBS ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.NormalPositionT1_Breaker ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.NormalPositionT2_Breaker ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.NormalPositionT3_Breaker ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.NormalPositionT4_Breaker ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.NormalPositionT5_Breaker ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)r.IsFPI_C1 ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)r.IsFPI_C2 ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)r.IsFPI_C3 ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)r.IsFPI_C4 ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)r.IsFPI_C5 ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.Section ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.AssetCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)r.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.Village ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)r.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)r.SurveyorRemarks ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)r.Latitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)r.Longitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = isInsert ? DateTime.Now : (object?)r.CreatedDate ?? DBNull.Value });
        }

        private RingMainUnit ReadRingMainUnit(NpgsqlDataReader dr)
        {
            return new RingMainUnit
            {
                RingMainUnitID = Convert.ToInt32(dr["RMUID"]),
                Name = dr["Name"]?.ToString(),
                Voltage = dr["Voltage"]?.ToString(),
                RMULocationName = dr["RMULocationName"]?.ToString(),
                RMULocationCode = dr["RMULocationCode"]?.ToString(),
                NumberOfRMUs = dr["NumberOfRMUs"] as int?,
                RMUUnitID = dr["RMUUnitID"]?.ToString(),
                RMUSerialNumber = dr["RMUSerialNumber"]?.ToString(),
                RMUType = dr["RMUType"]?.ToString(),
                DTRCode1 = dr["DTRCode1"] as int?,
                DTRCode2 = dr["DTRCode2"] as int?,
                DTRCode3 = dr["DTRCode3"] as int?,
                DTRCode4 = dr["DTRCode4"] as int?,
                DTRCode5 = dr["DTRCode5"] as int?,
                NormalPositionC1_LBS = dr["NormalPositionC1_LBS"]?.ToString(),
                NormalPositionC2_LBS = dr["NormalPositionC2_LBS"]?.ToString(),
                NormalPositionC3_LBS = dr["NormalPositionC3_LBS"]?.ToString(),
                NormalPositionC4_LBS = dr["NormalPositionC4_LBS"]?.ToString(),
                NormalPositionC5_LBS = dr["NormalPositionC5_LBS"]?.ToString(),
                NormalPositionT1_Breaker = dr["NormalPositionT1_Breaker"]?.ToString(),
                NormalPositionT2_Breaker = dr["NormalPositionT2_Breaker"]?.ToString(),
                NormalPositionT3_Breaker = dr["NormalPositionT3_Breaker"]?.ToString(),
                NormalPositionT4_Breaker = dr["NormalPositionT4_Breaker"]?.ToString(),
                NormalPositionT5_Breaker = dr["NormalPositionT5_Breaker"]?.ToString(),
                IsFPI_C1 = dr["IsFPI_C1"] as bool?,
                IsFPI_C2 = dr["IsFPI_C2"] as bool?,
                IsFPI_C3 = dr["IsFPI_C3"] as bool?,
                IsFPI_C4 = dr["IsFPI_C4"] as bool?,
                IsFPI_C5 = dr["IsFPI_C5"] as bool?,
                Town = dr["Town"]?.ToString(),
                Section = dr["Section"]?.ToString(),
                AssetCode = dr["AssetCode"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                Latitude = dr["Latitude"] != DBNull.Value ? Convert.ToDouble(dr["Latitude"]) : null,
                Longitude = dr["Longitude"] != DBNull.Value ? Convert.ToDouble(dr["Longitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion

        #region Support Structure Logic

        [HttpGet("supportstructures")]
        public async Task<IActionResult> GetAllSupportStructures()
        {
            List<SupportStructure> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"SupportStructure\"", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read()) list.Add(ReadSupportStructure(dr));
            return Ok(list);
        }

        [HttpPost("supportstructures")]
        public async Task<IActionResult> InsertSupportStructure(SupportStructure structure)
        {
            try
            {
                string? imagePath = await SaveImage(structure.ImageBase64, "Pole");
                using NpgsqlConnection con = GetConnection();
                // 32 Parameters ($1 to $32)
                string sql = "SELECT public.\"proc_InsertSupportStructure\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29,$30,$31,$32)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapSupportStructureParameters(cmd, structure, imagePath, true);
                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "Support Structure inserted successfully", path = imagePath });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        private void MapSupportStructureParameters(NpgsqlCommand cmd, SupportStructure s, string path, bool isInsert)
        {
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.KSEB_Pole_Code ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)s.FeederCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.FeederName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.SubType ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.PoleStructure ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)s.CutPoint ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)s.Earthing ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)s.GenerationInjection ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)s.Interlink ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)s.FeederCode1 ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)s.FeederCode2 ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)s.DTRCode1 ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)s.DTRCode2 ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)s.DTRCode3 ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)s.DTRCode4 ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)s.PoleHeight ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.PoleType ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)s.Streetlight ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)s.StreetlightAutomaticController ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)s.StreetlightSolarPowered ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)s.PoleMountedEVCharger ?? DBNull.Value });

            // Base/Location fields
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)s.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.Village ?? DBNull.Value });

            // Survey Metadata
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)s.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)s.SurveyorRemarks ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)s.Latitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)s.Longitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });

            if (isInsert)
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
            else
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = (object?)s.CreatedDate ?? DBNull.Value });
        }

        private SupportStructure ReadSupportStructure(NpgsqlDataReader dr)
        {
            return new SupportStructure
            {
                SupportStructureID = Convert.ToInt32(dr["SupportStructureID"]),
                KSEB_Pole_Code = dr["KSEB_Pole_Code"]?.ToString(),
                FeederCode = dr["FeederCode"] as int?,
                FeederName = dr["FeederName"]?.ToString(),
                SubType = dr["SubType"]?.ToString(),
                PoleStructure = dr["PoleStructure"]?.ToString(),
                CutPoint = dr["CutPoint"] as bool?,
                Earthing = dr["Earthing"] as bool?,
                GenerationInjection = dr["GenerationInjection"] as bool?,
                Interlink = dr["Interlink"] as bool?,
                FeederCode1 = dr["FeederCode1"] as int?,
                FeederCode2 = dr["FeederCode2"] as int?,
                DTRCode1 = dr["DTRCode1"] as int?,
                DTRCode2 = dr["DTRCode2"] as int?,
                DTRCode3 = dr["DTRCode3"] as int?,
                DTRCode4 = dr["DTRCode4"] as int?,
                PoleHeight = dr["PoleHeight"] != DBNull.Value ? Convert.ToDouble(dr["PoleHeight"]) : null,
                PoleType = dr["PoleType"]?.ToString(),
                Streetlight = dr["Streetlight"] as bool?,
                StreetlightAutomaticController = dr["StreetlightAutomaticController"] as bool?,
                StreetlightSolarPowered = dr["StreetlightSolarPowered"] as bool?,
                PoleMountedEVCharger = dr["PoleMountedEVCharger"] as bool?,
                Town = dr["Town"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                Latitude = dr["Latitude"] != DBNull.Value ? Convert.ToDouble(dr["Latitude"]) : null,
                Longitude = dr["Longitude"] != DBNull.Value ? Convert.ToDouble(dr["Longitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion

        #region Switch Asset Logic

        [HttpGet("switchassets")]
        public async Task<IActionResult> GetAllSwitchAssets()
        {
            List<SwitchAsset> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"SwitchAsset\"", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read()) list.Add(ReadSwitchAsset(dr));
            return Ok(list);
        }

        [HttpPost("switchassets")]
        public async Task<IActionResult> InsertSwitchAsset(SwitchAsset asset)
        {
            try
            {
                string? imagePath = await SaveImage(asset.ImageBase64, "Switch");
                using NpgsqlConnection con = GetConnection();
                // 23 Parameters ($1 to $23) matching your SQL signature
                string sql = "SELECT public.\"proc_InsertSwitchAsset\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapSwitchAssetParameters(cmd, asset, imagePath, true);
                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "Switch Asset inserted successfully", path = imagePath });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        private static void MapSwitchAssetParameters(NpgsqlCommand cmd, SwitchAsset a, string path, bool isInsert)
        {
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.LocationName ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.PoleStructureCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.InstalledLocation ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.SubType ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)a.Motorised ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.FromElement ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.ToElement ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.VoltageKV ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.DefaultPosition ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)a.NormalRatedCurrent ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.Make ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.SerialNumber ?? DBNull.Value });

            // Geographic/Location Fields
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.Town ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)a.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.Village ?? DBNull.Value });

            // Survey Metadata
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Date, Value = (object?)a.SurveyDate ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.SurveyedBy ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)a.SurveyorRemarks ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)a.Latitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)a.Longitude ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });

            if (isInsert)
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
            else
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = (object?)a.CreatedDate ?? DBNull.Value });
        }

        private static SwitchAsset ReadSwitchAsset(NpgsqlDataReader dr)
        {
            return new SwitchAsset
            {
                SwitchAssetID = Convert.ToInt32(dr["SwitchID"]),
                LocationName = dr["LocationName"]?.ToString(),
                PoleStructureCode = dr["PoleStructureCode"]?.ToString(),
                InstalledLocation = dr["InstalledLocation"]?.ToString(),
                SubType = dr["SubType"]?.ToString(),
                Motorised = dr["Motorised"] as bool?,
                FromElement = dr["FromElement"]?.ToString(),
                ToElement = dr["ToElement"]?.ToString(),
                VoltageKV = dr["VoltageKV"] == DBNull.Value ? null : dr["VoltageKV"].ToString(),
                DefaultPosition = dr["DefaultPosition"]?.ToString(),
                NormalRatedCurrent = dr["NormalRatedCurrent"] as int?,
                Make = dr["Make"]?.ToString(),
                SerialNumber = dr["SerialNumber"]?.ToString(),
                Town = dr["Town"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                SurveyDate = dr["SurveyDate"] as DateTime?,
                SurveyedBy = dr["SurveyedBy"]?.ToString(),
                SurveyorRemarks = dr["SurveyorRemarks"]?.ToString(),
                Latitude = dr["Latitude"] != DBNull.Value ? Convert.ToDouble(dr["Latitude"]) : null,
                Longitude = dr["Longitude"] != DBNull.Value ? Convert.ToDouble(dr["Longitude"]) : null,
                ImageUrl = dr["ImageUrl"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion

        #region CSS Logic

        [HttpGet("css")]
        public async Task<IActionResult> GetAllCSS()
        {
            List<CSS> list = new();
            using NpgsqlConnection con = GetConnection();
            using NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM public.\"CSS\"", con);
            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();
            while (dr.Read()) list.Add(ReadCSS(dr));
            return Ok(list);
        }

        [HttpPost("css")]
        public async Task<IActionResult> InsertCSS(CSS css)
        {
            try
            {
                string? imagePath = await SaveImage(css.ImageBase64, "CSS");
                using NpgsqlConnection con = GetConnection();
                // 19 Parameters ($1 to $19) matching your SQL signature
                string sql = "SELECT public.\"proc_InsertCSS\"($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19)";
                using NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                MapCSSParameters(cmd, css, imagePath, true);
                await con.OpenAsync();
                await cmd.ExecuteScalarAsync();
                return Ok(new { message = "CSS inserted successfully", path = imagePath });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        private void MapCSSParameters(NpgsqlCommand cmd, CSS c, string path, bool isInsert)
        {
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.Name ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)c.CSSCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.CapacityKVA ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.HighVoltageSideVolts ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.HTProtection ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Boolean, Value = (object?)c.LightningArrester ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.LTProtection ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.LowSideVoltage ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.VectorGroup ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.Shape ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = (object?)c.SectionCode ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.Panchayath ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.Village ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)c.LocationCodeX ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Double, Value = (object?)c.LocationCodeY ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)c.Coordinates ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)path ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = (object?)c.SurveyorRemarks ?? DBNull.Value });

            if (isInsert)
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = DateTime.Now });
            else
                cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Timestamp, Value = (object?)c.CreatedDate ?? DBNull.Value });
        }

        private CSS ReadCSS(NpgsqlDataReader dr)
        {
            return new CSS
            {
                CSSID = Convert.ToInt32(dr["CSSID"]),
                Name = dr["Name"]?.ToString(),
                CSSCode = dr["CSSCode"] as int?,
                CapacityKVA = dr["CapacityKVA"]?.ToString(),
                HighVoltageSideVolts = dr["HighVoltageSideVolts"]?.ToString(),
                HTProtection = dr["HTProtection"]?.ToString(),
                LightningArrester = dr["LightningArrester"] as bool?,
                LTProtection = dr["LTProtection"]?.ToString(),
                LowSideVoltage = dr["LowSideVoltage"]?.ToString(),
                VectorGroup = dr["VectorGroup"]?.ToString(),
                Shape = dr["Shape"]?.ToString(),
                SectionCode = dr["SectionCode"] as int?,
                Panchayath = dr["Panchayath"]?.ToString(),
                Village = dr["Village"]?.ToString(),
                LocationCodeX = dr["LocationCodeX"] != DBNull.Value ? Convert.ToDouble(dr["LocationCodeX"]) : null,
                LocationCodeY = dr["LocationCodeY"] != DBNull.Value ? Convert.ToDouble(dr["LocationCodeY"]) : null,
                Coordinates = dr["Coordinates"]?.ToString(),
                ImageUrl = dr["ImageUrl"]?.ToString(),
                SurveyorRemarks = dr["SurveyRemarks"]?.ToString(),
                CreatedDate = dr["CreatedDate"] as DateTime?
            };
        }

        #endregion

        #region Common Helpers

        private async Task<string?> SaveImage(string? base64, string prefix)
        {
            if (string.IsNullOrEmpty(base64)) return null;

            try
            {
                if (base64.Contains(",")) base64 = base64.Split(',')[1];

                base64 = new string(base64.Where(c => !char.IsWhiteSpace(c)).ToArray());

                byte[] bytes = Convert.FromBase64String(base64);

                string webRootPath = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

                string folderName = "Images";
                string folderPath = Path.Combine(webRootPath, folderName);

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fileName = $"{prefix}_{Guid.NewGuid()}.jpg";
                string fullPath = Path.Combine(folderPath, fileName);

                await System.IO.File.WriteAllBytesAsync(fullPath, bytes);

                return $"/{folderName}/{fileName}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Image Save Error: {ex.Message}");
                return null;
            }
        }

        #endregion
    }
}


