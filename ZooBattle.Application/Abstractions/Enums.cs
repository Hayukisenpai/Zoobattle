namespace ZooBattle.Application.Abstractions;

public enum BattleChoice { Attack, Skill, Defend, UseFood, Surrender }

public enum PrepareChoice { Fight, Feed, Info, GiveUp }

public enum MessageKind { Info, Success, Warning, Danger, Highlight }

public enum BattleEventType { RoundStart, Info, PlayerHit, MonsterHit, Dodge, Heal, Stun, Skill, Defend }
