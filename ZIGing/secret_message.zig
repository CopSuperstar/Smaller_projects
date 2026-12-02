const std = @import("std");
const testing = std.testing;

pub fn main() !void {}

const Message = struct {
    id: u32,
    text: []const u8,
    priority: u8,
    is_read: bool,
};

const RegistryError = error{
    Full,
    DuplicateId,
    NotFound,
    InvalidPriority,
};

const Registry = struct {
    messages: [8]Message = undefined,
    len: usize = 0,

    fn add(self: *Registry, m: Message) !void {
        if (self.len == 8) {
            return error.Full;
        }
        if (m.priority < 1 or m.priority > 5) {
            return error.InvalidPriority;
        }
        for (self.messages[0..self.len]) |msg| {
            if (m.id == msg.id) {
                return error.DuplicateId;
            }
        }
        self.messages[self.len] = m;
        self.len += 1;
    }
    fn findIndex(self: *Registry, Id: u32) ?usize {
        for (self.messages[0..self.len], 0..) |msg, i| {
            if (msg.id == Id) {
                return i;
            }
        }
        return null;
    }
    fn find(self: *Registry, Id: u32) ?*Message {
        for (self.messages[0..self.len], 0..) |msg, i| {
            if (msg.id == Id) {
                return &self.messages[i];
            }
        }
        return null;
    }
    fn remove(self: *Registry, Id: u32) !void {
        for (self.messages[0..self.len]) |*msg| {
            if (msg.id == Id) {
                msg.* = self.messages[self.len - 1]; // Im beeing a smartass, hopefully; order is for bozos
                self.len = self.len - 1;
                return;
            }
        }
        return error.NotFound;
    }
    fn markAsRead(self: *Registry, Id: u32) !void {
        for (self.messages[0..self.len]) |*msg| {
            if (msg.id == Id) {
                msg.*.is_read = true;
                return;
            }
        }
        return error.NotFound;
    }
    fn getTextOrDefault(self: *Registry, Id: u32) []const u8 {
        if (self.find(Id)) |msg| {
            return msg.text;
        }
        return "UNKNOWN";
    }
    fn getPriority(self: *Registry, Id: u32) RegistryError!u8 {
        const msg = self.find(Id) orelse return error.NotFound;
        return msg.priority;
    }
    fn addIgnoringDuplicate(self: *Registry, m: Message) !void {
        self.add(m) catch |err| {
            switch (err) {
                RegistryError.DuplicateId => {},
                else => return err,
            }
        };
    }
    fn priorityLabel(self: *Registry, Id: u32) RegistryError![]const u8 {
        if (self.getPriority(Id)) |priority|
            return switch (priority) {
                1 => "LOW",
                2 => "LOW",
                3 => "NORMAL",
                4 => "NORMAL",
                5 => "URGENT",
                else => unreachable,
            }
        else |err| {
            return err;
        }
    }
    fn activeMessages(self: *Registry) []Message {
        return self.messages[0..self.len];
    }
    fn firstMessage(self: *Registry) ?*Message {
        if (self.len == 0) {
            return null;
        }
        return &self.messages[0];
    }
};
test "add and findIndex happy path" {
    var reg: Registry = .{};
    try reg.add(.{ .id = 10, .text = "hi", .priority = 3, .is_read = false });

    try testing.expectEqual(@as(usize, 1), reg.len);
    try testing.expectEqual(@as(?usize, 0), reg.findIndex(10));
    try testing.expectEqual(@as(?usize, null), reg.findIndex(999));
}
test "getTextOrDefault returns fallback when missing" {
    var reg: Registry = .{};
    try testing.expectEqualStrings("UNKNOWN", reg.getTextOrDefault(42));
}
