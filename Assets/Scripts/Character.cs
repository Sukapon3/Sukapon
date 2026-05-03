using UnityEngine;
using System.Collections.Generic;

public class Character
{
    public string Name { get; private set; }
    public Sprite CharacterSprite { get; private set; }
    public Vector2 Position { get; private set; }
    private Dictionary<string, int> friendshipLevels;

    public Character(string name, Sprite sprite, Vector2 position)
    {
        Name = name;
        CharacterSprite = sprite;
        Position = position;
        friendshipLevels = new Dictionary<string, int>();
    }

    public void Move(Vector2 newPosition)
    {
        Position = newPosition;
    }

    public void InteractWith(Character otherCharacter)
    {
        Debug.Log(Name + " interacted with " + otherCharacter.Name);
        IncreaseFriendship(otherCharacter.Name, 1);
    }

    public void IncreaseFriendship(string characterName, int amount)
    {
        if (friendshipLevels.ContainsKey(characterName))
        {
            friendshipLevels[characterName] += amount;
        }
        else
        {
            friendshipLevels[characterName] = amount;
        }
    }

    public int GetFriendshipLevel(string characterName)
    {
        return friendshipLevels.ContainsKey(characterName) ? friendshipLevels[characterName] : 0;
    }
}