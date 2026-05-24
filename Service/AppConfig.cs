namespace AlonAppGame.Service
{
    // ===================================================================
    //  מפתחות API לשירותים חיצוניים.
    //  החלף את הערכים שלמטה בערכים שלך מ-console.groq.com.
    // ===================================================================
    public static class AppConfig
    {
        // מפתח Groq API (חינמי, ללא דרישת גיל/כרטיס אשראי).
        // איך משיגים: console.groq.com → API Keys → Create API Key
        public const string GroqApiKey = "YOUR_GROQ_API_KEY_HERE";

        // המודל בו נשתמש — Llama 3.3 70B מהיר ואיכותי, חינמי ב-Groq
        public const string GroqModel = "llama-3.3-70b-versatile";
    }
}
