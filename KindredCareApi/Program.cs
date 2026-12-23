using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();
app.UseCors("AllowFrontend");

string cs = builder.Configuration.GetConnectionString("KindredCareDB")!;

app.MapGet("/", () => Results.Ok("KindredCareApi is running!"));

app.MapGet("/api/children", () =>
{
    var list = new List<object>();
    using var con = new SqlConnection(cs);
    con.Open();
    using var cmd = new SqlCommand("SELECT child_id, full_name, age, gender, wing_name FROM children", con);
    using var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
        list.Add(new
        {
            child_id = reader.GetInt32(0),
            full_name = reader.GetString(1),
            age = reader.GetInt32(2),
            gender = reader.GetString(3),
            wing_name = reader.GetString(4)
        });
    }
    return Results.Ok(list);
});

app.MapPost("/api/children", (ChildInput input) =>
{
    try
    {
        using var con = new SqlConnection(cs);
        con.Open();
        string sql = "INSERT INTO children (child_id, full_name, age, gender, wing_name) VALUES (@id, @name, @age, @gender, @wing)";
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@id", input.child_id);
        cmd.Parameters.AddWithValue("@name", input.full_name);
        cmd.Parameters.AddWithValue("@age", input.age);
        cmd.Parameters.AddWithValue("@gender", input.gender);
        cmd.Parameters.AddWithValue("@wing", input.wing_name);
        cmd.ExecuteNonQuery();
        return Results.Ok(new { message = "Child saved!", child_id = input.child_id });
    }
    catch (SqlException ex) { return Results.BadRequest(new { error = ex.Message }); }
});

app.MapGet("/api/care-support", () =>
{
    var list = new List<object>();
    using var con = new SqlConnection(cs);
    con.Open();
    using var cmd = new SqlCommand("SELECT support_id, child_id, support_type, support_category, support_status FROM care_support", con);
    using var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
        list.Add(new
        {
            support_id = reader.GetInt32(0),
            child_id = reader.GetInt32(1),
            support_type = reader.GetString(2),
            support_category = reader.GetString(3),
            support_status = reader.GetString(4)
        });
    }
    return Results.Ok(list);
});

app.MapPost("/api/care-support", (SupportInput input) =>
{
    try
    {
        using var con = new SqlConnection(cs);
        con.Open();
        string sql = "INSERT INTO care_support (support_id, child_id, support_type, support_category, support_status) VALUES (@sid, @cid, @type, @cat, @status)";
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@sid", input.support_id);
        cmd.Parameters.AddWithValue("@cid", input.child_id);
        cmd.Parameters.AddWithValue("@type", input.support_type);
        cmd.Parameters.AddWithValue("@cat", input.support_category);
        cmd.Parameters.AddWithValue("@status", input.support_status);
        cmd.ExecuteNonQuery();
        return Results.Ok(new { message = "Care support saved!", support_id = input.support_id });
    }
    catch (SqlException ex) { return Results.BadRequest(new { error = ex.Message }); }
});

app.MapGet("/api/sponsors", () =>
{
    var list = new List<object>();
    using var con = new SqlConnection(cs);
    con.Open();
    using var cmd = new SqlCommand("SELECT sponsor_id, sponsor_name, email, sponsor_type FROM sponsors", con);
    using var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
        list.Add(new
        {
            sponsor_id = reader.GetInt32(0),
            sponsor_name = reader.GetString(1),
            email = reader.GetString(2),
            sponsor_type = reader.GetString(3)
        });
    }
    return Results.Ok(list);
});

app.MapPost("/api/sponsors", (SponsorInput input) =>
{
    try
    {
        using var con = new SqlConnection(cs);
        con.Open();
        string sql = "INSERT INTO sponsors (sponsor_id, sponsor_name, email, sponsor_type) VALUES (@id, @name, @email, @type)";
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@id", input.sponsor_id);
        cmd.Parameters.AddWithValue("@name", input.sponsor_name);
        cmd.Parameters.AddWithValue("@email", input.email);
        cmd.Parameters.AddWithValue("@type", input.sponsor_type);
        cmd.ExecuteNonQuery();
        return Results.Ok(new { message = "Sponsor saved!", sponsor_id = input.sponsor_id });
    }
    catch (SqlException ex) { return Results.BadRequest(new { error = ex.Message }); }
});

app.MapGet("/api/donations", () =>
{
    var list = new List<object>();
    using var con = new SqlConnection(cs);
    con.Open();
    using var cmd = new SqlCommand("SELECT donation_id, sponsor_id, amount, payment_method FROM donations", con);
    using var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
        list.Add(new
        {
            donation_id = reader.GetInt32(0),
            sponsor_id = reader.GetInt32(1),
            amount = reader.GetDecimal(2),
            payment_method = reader.GetString(3)
        });
    }
    return Results.Ok(list);
});

app.MapPost("/api/donations", (DonationInput input) =>
{
    try
    {
        using var con = new SqlConnection(cs);
        con.Open();
        string sql = "INSERT INTO donations (donation_id, sponsor_id, amount, payment_method) VALUES (@did, @sid, @amt, @method)";
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@did", input.donation_id);
        cmd.Parameters.AddWithValue("@sid", input.sponsor_id);
        cmd.Parameters.AddWithValue("@amt", input.amount);
        cmd.Parameters.AddWithValue("@method", input.payment_method);
        cmd.ExecuteNonQuery();
        return Results.Ok(new { message = "Donation saved!", donation_id = input.donation_id });
    }
    catch (SqlException ex) { return Results.BadRequest(new { error = ex.Message }); }
});

app.MapGet("/api/enrollments", () =>
{
    var list = new List<object>();
    using var con = new SqlConnection(cs);
    con.Open();
    using var cmd = new SqlCommand("SELECT enrollment_id, child_id, support_id, enrollment_status FROM enrollments", con);
    using var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
        list.Add(new
        {
            enrollment_id = reader.GetInt32(0),
            child_id = reader.GetInt32(1),
            support_id = reader.GetInt32(2),
            enrollment_status = reader.GetString(3)
        });
    }
    return Results.Ok(list);
});

app.MapPost("/api/enrollments", (EnrollmentInput input) =>
{
    try
    {
        using var con = new SqlConnection(cs);
        con.Open();
        string sql = "INSERT INTO enrollments (enrollment_id, child_id, support_id, enrollment_status) VALUES (@eid, @cid, @sid, @status)";
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@eid", input.enrollment_id);
        cmd.Parameters.AddWithValue("@cid", input.child_id);
        cmd.Parameters.AddWithValue("@sid", input.support_id);
        cmd.Parameters.AddWithValue("@status", input.enrollment_status);
        cmd.ExecuteNonQuery();
        return Results.Ok(new { message = "Enrollment saved!", enrollment_id = input.enrollment_id });
    }
    catch (SqlException ex) { return Results.BadRequest(new { error = ex.Message }); }
});

app.MapGet("/api/feedback", () =>
{
    var list = new List<object>();
    using var con = new SqlConnection(cs);
    con.Open();
    using var cmd = new SqlCommand("SELECT feedback_id, sender_name, rating, comments, response_status FROM feedback", con);
    using var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
        list.Add(new
        {
            feedback_id = reader.GetInt32(0),
            sender_name = reader.GetString(1),
            rating = reader.GetInt32(2),
            comments = reader.GetString(3),
            response_status = reader.GetString(4)
        });
    }
    return Results.Ok(list);
});

app.MapPost("/api/feedback", (FeedbackInput input) =>
{
    try
    {
        using var con = new SqlConnection(cs);
        con.Open();
        string sql = "INSERT INTO feedback (feedback_id, sender_name, rating, comments, response_status) VALUES (@fid, @sender, @rating, @comments, @status)";
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@fid", input.feedback_id);
        cmd.Parameters.AddWithValue("@sender", input.sender_name);
        cmd.Parameters.AddWithValue("@rating", input.rating);
        cmd.Parameters.AddWithValue("@comments", input.comments);
        cmd.Parameters.AddWithValue("@status", input.response_status);
        cmd.ExecuteNonQuery();
        return Results.Ok(new { message = "Feedback saved!", feedback_id = input.feedback_id });
    }
    catch (SqlException ex) { return Results.BadRequest(new { error = ex.Message }); }
});

app.Run();

record ChildInput(int child_id, string full_name, int age, string gender, string wing_name);
record SupportInput(int support_id, int child_id, string support_type, string support_category, string support_status);
record SponsorInput(int sponsor_id, string sponsor_name, string email, string sponsor_type);
record DonationInput(int donation_id, int sponsor_id, decimal amount, string payment_method);
record EnrollmentInput(int enrollment_id, int child_id, int support_id, string enrollment_status);
record FeedbackInput(int feedback_id, string sender_name, int rating, string comments, string response_status);
