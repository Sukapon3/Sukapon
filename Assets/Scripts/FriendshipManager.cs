using UnityEngine;
using System.Collections.Generic;

public class FriendshipManager : MonoBehaviour {
    private Dictionary<string, Dictionary<string, int>> friendships = new Dictionary<string, Dictionary<string, int>>();

    public void RecordInteraction(string character1, string character2) {
        if (!friendships.ContainsKey(character1)) {
            friendships[character1] = new Dictionary<string, int>();
        }

        if (!friendships[character1].ContainsKey(character2)) {
            friendships[character1][character2] = 0;
        }

        friendships[character1][character2]++;
        Debug.Log(character1 + " and " + character2 + " are now friends! Level: " + friendships[character1][character2]);
    }

    public int GetFriendshipLevel(string character1, string character2) {
        if (friendships.ContainsKey(character1) && friendships[character1].ContainsKey(character2)) {
            return friendships[character1][character2];
        }
        return 0;
    }

    public void DisplayAllFriendships() {
        foreach (var character in friendships) {
            foreach (var friendship in character.Value) {
                Debug.Log(character.Key + " & " + friendship.Key + " = Level " + friendship.Value);
            }
        }
    }
}