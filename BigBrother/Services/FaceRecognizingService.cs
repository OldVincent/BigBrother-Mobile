using Amazon.Rekognition;
using Amazon.Rekognition.Model;

namespace BigBrother.Services;

public class FaceRecognizingService : Service<FaceRecognizingService>
{
    private const string AwsAccessKey = "";
    private const string AwsSecretKey = "";

    private const string CollectionId = "BigBrotherUsers";
    
    AmazonRekognitionClient rekognitionClient = new AmazonRekognitionClient();
    
    public override Task Initialize()
    {
        throw new NotImplementedException();
    }
    
    public override ValueTask DisposeAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<string> SearchUser(MemoryStream bytes)
    {
        var request = new SearchUsersByImageRequest()
        {
            CollectionId = CollectionId,
            Image = new Image
            {
                Bytes = bytes
            },
        };
        var response = rekognitionClient.SearchUsersByImageAsync(request);
        return response.Result.UserMatches.MaxBy(match => match.Similarity)!.User.UserId;
    }

    public async Task CreateUser(string name)
    {
        var request = new CreateUserRequest()
        {
            CollectionId = CollectionId,
            UserId = name
        };
    }
    
}