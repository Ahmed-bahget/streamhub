namespace StreamHub.Domain.Enums;

public enum UserRole { Viewer = 0, Streamer = 1, Admin = 2 }
public enum StreamVisibility { Public = 0, Private = 1 }
public enum StreamSourceType { WebRtc = 0, Rtmp = 1, Both = 2 }
public enum StreamStatus { Draft = 0, Live = 1, Ended = 2 }
public enum UploadPurpose { Avatar = 0, Thumbnail = 1, Attachment = 2 }
public enum UploadStatus { Pending = 0, Ready = 1, Rejected = 2, Deleted = 3 }
public enum ReactionTargetType { Stream = 0, Comment = 1 }
