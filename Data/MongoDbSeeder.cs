using SpringExam.Models;
using MongoDB.Driver;

namespace SpringExam.Data
{
    /// <summary>
    /// MongoDB database seeder with mock data
    /// </summary>
    public static class MongoDbSeeder
    {
        /// <summary>
        /// Seed the MongoDB database with sample exams
        /// </summary>
        public static async Task SeedAsync(MongoDbContext context)
        {
            try
            {
                // Create collections if they don't exist
                await context.CreateCollectionsIfNotExistAsync();

                // Create indexes first
                await context.CreateIndexesAsync();

                // Seed sample exams if collection is empty
                var existingExams = await context.Exams.CountDocumentsAsync(FilterDefinition<Exam>.Empty);
                if (existingExams == 0)
                {
                    var mockExams = GenerateMockExams();
                    await context.Exams.InsertManyAsync(mockExams);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during seeding: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Generate realistic mock exam data
        /// </summary>
        private static List<Exam> GenerateMockExams()
        {
            var exams = new List<Exam>();
            var now = DateTime.UtcNow;

            var examQuestions = new[]
            {
                new
                {
                    Question = "ประเทศไทยมีชื่ออย่างไรในอดีต?",
                    Options = new[] { "สยาม", "อินโดจีน", "พระนครศรีอยุธยา", "ลำพูน" }
                },
                new
                {
                    Question = "กษัตริย์พระองค์แรกของราชวงศ์จักรีคือพระใคร?",
                    Options = new[] { "พระบาทสมเด็จพระจุลจอมเกล้าเจ้าอยู่หัว", "พระบาทสมเด็จพระจุลจอมเกล้าเจ้าอยู่หัว รัชกาลที่ 4", "พระบาทสมเด็จปรมินทรมหาภูมิพลอดุลยเดช", "พระบาทสมเด็จพระมหากษัตริย์" }
                },
                new
                {
                    Question = "เมืองหลวงของประเทศไทยปัจจุบันคืออะไร?",
                    Options = new[] { "อยุธยา", "กรุงเทพมหานคร", "พิษณุโลก", "สุโขทัย" }
                },
                new
                {
                    Question = "ลำน้ำสายใหญ่ของประเทศไทยคือ?",
                    Options = new[] { "น้ำเมยน", "แม่นำเจ้าพระยา", "น้ำปิง", "น้ำยม" }
                },
                new
                {
                    Question = "ภูเขาที่สูงที่สุดในประเทศไทยคือ?",
                    Options = new[] { "ดอยอินทนนท์", "ดอยหลวงชิวิตชัย", "พระธาตุดอยสุเทพ", "เขาใหญ่" }
                },
                new
                {
                    Question = "อักษรไทยที่ใช้ในปัจจุบันมีกี่พยัญชนะ?",
                    Options = new[] { "32 ตัว", "44 ตัว", "48 ตัว", "50 ตัว" }
                },
                new
                {
                    Question = "สมเด็จพระนเรศวรมหาราช เป็นพระราชโอรสของใคร?",
                    Options = new[] { "สมเด็จพระมหินทร", "พระสมเด็จ", "พระเจ้ากาวิลาส", "สมเด็จพระพรหม" }
                },
                new
                {
                    Question = "วันวิสาขบูชา ถูกกำหนดให้เป็นวันสำคัญเพื่อเนื่องจากเหตุใด?",
                    Options = new[] { "วันคนหาญ", "วันชาตินายก", "วันเกิด วัน ตรัสรู้ และวันปรินิพพานของพระพุทธเจ้า", "วันสถาปนารัฐธรรมชาติ" }
                },
                new
                {
                    Question = "ภาษาไทยมีกี่ภูมิภาค?",
                    Options = new[] { "3 ภูมิภาค", "4 ภูมิภาค", "5 ภูมิภาค", "6 ภูมิภาค" }
                },
                new
                {
                    Question = "กรุงเทพมหานครก่อตั้งขึ้นเมื่อใด?",
                    Options = new[] { "พ.ศ. 2310", "พ.ศ. 2325", "พ.ศ. 2330", "พ.ศ. 2335" }
                },
                new
                {
                    Question = "เครื่องสักขพระโขณฑจำนวนกี่องค์ สมบูรณ์?",
                    Options = new[] { "3 องค์", "5 องค์", "7 องค์", "9 องค์" }
                },
                new
                {
                    Question = "พระชัยสุริยทัศน์คือ?",
                    Options = new[] { "เสาว่าง", "มงกุฎทองคำ", "ธงชาติไทย", "ตราแผ่นดินไทย" }
                },
                new
                {
                    Question = "ขนาดของธงชาติไทยเป็นอัตราส่วนเท่ากับ?",
                    Options = new[] { "1:2", "2:3", "3:4", "4:5" }
                },
                new
                {
                    Question = "สี่แม่ขลุ่มคือ?",
                    Options = new[] { "แม่ขลุ่มลาวเก่า", "แม่ขลุ่มตะวันตก", "แม่ขลุ่มตะวันออก", "ทั้ง 1, 2, 3 ถูกต้อง" }
                },
                new
                {
                    Question = "จังหวัรละครใกล้เคียงกับกรุงเทพมหานครมากที่สุดคือ?",
                    Options = new[] { "สมุทรปราการ", "นนทบุรี", "สตูล", "ตรัง" }
                }
            };

            int number = 1;
            foreach (var question in examQuestions)
            {
                var exam = new Exam
                {
                    Number = number++,
                    Question = question.Question,
                    Option1 = question.Options[0],
                    Option2 = question.Options[1],
                    Option3 = question.Options[2],
                    Option4 = question.Options[3],
                    CreatedAt = now,
                    UpdatedAt = now
                };

                exams.Add(exam);
            }

            return exams;
        }
    }
}
