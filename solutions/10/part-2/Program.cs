var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\10\\input.example");

var answer = 1L;

int[,] deltaMap = new int[4, 2] { { -1, 0 }, { 0, 1 }, { 1, 0 }, { 0, -1 } };

var regionMap = new List<string>();
foreach (var line in input)
    if (string.IsNullOrWhiteSpace(line))
        parseRegion();
    else
        regionMap.Add(line);
parseRegion();






void parseRegion()
{
    var roomCount = regionMap[1].Split('@').Length - 1;
    var roomWidth = ((regionMap[0].Length - 1) / roomCount) + 1;

    var steps = new int[roomCount, regionMap[0].Length * regionMap.Count, 4];

    for (var r = 0; r < roomCount; r++)
    {
        var startX = r * (roomWidth - 1);
        for (var y = 1; y < regionMap.Count - 1; y++)
        {
            for (var x = startX + 1; x < startX + roomWidth - 1; x++)
            {
                if (!regionMap[y][x].Equals('#')) // only store paths
                {
                    var index = y * roomWidth + x;
                    for (var dir = 0; dir < 4; dir++)
                    {
                        var dY = y + deltaMap[dir, 0];
                        var dX = x + deltaMap[dir, 1];

                        if (!regionMap[dY][dX].Equals('#'))
                            steps[r, index, dir] = dY * roomWidth + x;
                        else
                            steps[r, index, dir] = index; // blocked
                    }
                }
            }
        }
    }

    regionMap = [];
}





//var regions = new List<Region>();

//var regionMap = new List<string>();
//foreach (var line in input)
//    if (string.IsNullOrWhiteSpace(line))
//        parseRegion();
//    else
//        regionMap.Add(line);
//parseRegion();

//foreach (var region in regions)
//{
//    //answer *= region.instructionCount;

//}

//Console.WriteLine(answer);

//void parseRegion()
//{
//    var region = new Region(regionMap.Count, regionMap[0].Length);
//    for (var y = 0; y < regionMap.Count; y++)
//        for (var x = 0; x < regionMap[0].Length; x++)
//            region.tiles[y, x] = new Tile(regionMap[y][x]);

//    region.InitRobots();
//    regions.Add(region);
//    regionMap = [];
//}

//class Region(int height, int width)
//{
//    public static int[,] deltaMap = new int[4, 2] { { -1, 0 }, { 0, 1 }, { 1, 0 }, { 0, -1 } };
//    public int height = height;
//    public int width = width;
//    public Tile[,] tiles = new Tile[height, width];
//    public List<Robot> robots = [];
//    //public int instructionCount = 0;

//    public void InitRobots()
//    {
//        for (var y = 0; y < height; y++)
//            for (var x = 0; x < width; x++)
//                if (tiles[y, x].symbol.Equals('@'))
//                    robots.Add(new Robot(y, x));

//        foreach (var robot in robots)
//        {
//            Move(robot, [], string.Empty, robot.y, robot.x, 1);
//            //instructionCount += robot.instructionCount;
//            Console.WriteLine(robot.path);
//        }
//        Console.WriteLine();
//    }

//    public void Move(Robot robot, List<Tile> visited, string path, int y, int x, int steps)
//    {
//        visited.Add(tiles[y, x]);
//        for (var dir = 0; dir < 4; dir++)
//        {
//            var dY = y + deltaMap[dir, 0];
//            var dX = x + deltaMap[dir, 1];

//            if (tiles[dY, dX].containsShelter)
//            {
//                if (robot.instructionCount > steps)
//                {
//                    robot.instructionCount = steps;
//                    robot.path = path.Replace('0', 'U').Replace('1', 'R').Replace('2', 'D').Replace('3', 'L');
//                }
//            }
//            else if (tiles[dY, dX].isPath && !visited.Contains(tiles[dY, dX]))
//            {
//                Move(robot, [.. visited], $"{path}{dir}", dY, dX, steps + 1);
//            }
//        }
//    }
//}

//class Tile(char symbol)
//{
//    public char symbol = symbol;
//    public bool isPath = !symbol.Equals('#');
//    public bool containsShelter = symbol.Equals('S');
//}

//class Robot(int y, int x)
//{
//    public int y = y;
//    public int x = x;
//    public int instructionCount = int.MaxValue;
//    public string path = string.Empty;
//}