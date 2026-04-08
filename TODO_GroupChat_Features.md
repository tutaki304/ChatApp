# ?? TODO LIST - ChatApp Group Chat Features

## ? COMPLETED (13/11/2024)

- [x] Database schema for group chat
- [x] ChatRoom model with IsGroup flag
- [x] RoomMember model with IsAdmin flag
- [x] Entity Framework relationships configuration
- [x] GetRecentChats() supports both 1-1 and group chats
- [x] API: GetAllUsers() (async)
- [x] API: CreateGroup()
- [x] UI: Create Group modal
- [x] UI: Member selection with search
- [x] UI: Group icon (??) in sidebar
- [x] UI: Group badge display
- [x] UI: Member count display
- [x] Migration: AddGroupChatColumns
- [x] API: DeleteGroup() - **NEW (13/11/2024)**
- [x] UI: Delete Group button (admin only) - **NEW**
- [x] Double confirmation before delete - **NEW**
- [x] Check admin permissions (frontend + backend) - **NEW**

---

## ?? HIGH PRIORITY (Next Sprint)

### 1. Group Avatar Upload
**Files to modify:**
- `HomeController.cs` ? Add `UploadGroupAvatar()` API
- `Index.cshtml` ? Add file input in create group modal
- `appsettings.json` ? Add upload path configuration

**Tasks:**
- [ ] Add file upload input to modal
- [ ] Create API endpoint to handle file upload
- [ ] Store file path in `ChatRoom.GroupAvatar`
- [ ] Display avatar in sidebar instead of emoji
- [ ] Validate file type (jpg, png only)
- [ ] Limit file size (max 2MB)

**Estimated Time:** 4 hours

---

### 2. Display Sender Name in Group Messages
**Files to modify:**
- `ChatHub.cs` ? Include sender name in message
- `Index.cshtml` ? Update message rendering for groups
- `Message.cs` ? Add navigation to User (optional)

**Tasks:**
- [ ] Check if current room is group
- [ ] Display sender name above message bubble
- [ ] Different styling for own messages vs others
- [ ] Hover tooltip with full name

**Estimated Time:** 2 hours

---

### 3. Add/Remove Members
**Files to modify:**
- `HomeController.cs` ? Add `AddMember()`, `RemoveMember()` APIs
- `Index.cshtml` ? Add group settings button
- Create new view: `GroupSettings.cshtml`

**Tasks:**
- [ ] Create group settings modal/page
- [ ] API to add new members
- [ ] API to remove members (admin only)
- [ ] Validation: only admin can modify members
- [ ] Update RecentChats for new members
- [ ] Send notification to added members

**Estimated Time:** 6 hours

---

## ? MEDIUM PRIORITY

### 4. Rename Group
**Files to modify:**
- `HomeController.cs` ? Add `RenameGroup()` API
- Group settings UI

**Tasks:**
- [ ] Add "Edit Name" button in group settings
- [ ] API endpoint to update room name
- [ ] Validation: only admin can rename
- [ ] Update all members' recent chats
- [ ] Broadcast rename notification

**Estimated Time:** 2 hours

---

### 5. Leave Group
**Files to modify:**
- `HomeController.cs` ? Add `LeaveGroup()` API
- Group settings UI

**Tasks:**
- [ ] Add "Leave Group" button
- [ ] Remove user from RoomMembers
- [ ] Remove RecentChat entry
- [ ] If last member, delete group
- [ ] If admin leaves, transfer admin or delete group

**Estimated Time:** 3 hours

---

### 6. View Group Members List
**Files to modify:**
- `HomeController.cs` ? Add `GetGroupMembers()` API
- `Index.cshtml` ? Add members list view

**Tasks:**
- [ ] Create members list modal/sidebar
- [ ] Show member name, join date
- [ ] Show admin badge for admins
- [ ] Add search/filter members
- [ ] Show online status (if available)

**Estimated Time:** 4 hours

---

### 7. Group Info/Settings Page
**Files to modify:**
- Create `Views/Home/GroupSettings.cshtml`
- `HomeController.cs` ? Add `GroupSettings()` action

**Tasks:**
- [ ] Display group info (name, created date, creator)
- [ ] Show member count
- [ ] Display avatar
- [ ] Add edit buttons (admin only)
- [ ] Add leave button

**Estimated Time:** 5 hours

---

## ?? LOW PRIORITY

### 8. Transfer Admin Rights
**Tasks:**
- [ ] API to transfer admin
- [ ] Only current admin can transfer
- [ ] Update IsAdmin flags in database
- [ ] Notify new admin

**Estimated Time:** 3 hours

---

### 9. Message Reactions
**Tasks:**
- [ ] Add Reaction model (MessageId, UserId, Emoji)
- [ ] UI to add reaction to messages
- [ ] Display reaction count under message
- [ ] Only in group chats (optional: also 1-1)

**Estimated Time:** 8 hours

---

### 10. Group Description
**Tasks:**
- [ ] Add Description column to ChatRoom
- [ ] Add description input in create group modal
- [ ] Edit description in settings
- [ ] Display description in group info

**Estimated Time:** 2 hours

---

### 11. Mute/Unmute Group Notifications
**Tasks:**
- [ ] Add IsMuted column to RoomMember
- [ ] Toggle mute in group settings
- [ ] Skip notifications if muted
- [ ] Visual indicator for muted groups

**Estimated Time:** 3 hours

---

### 12. Pin Important Messages
**Tasks:**
- [ ] Add IsPinned column to Message
- [ ] UI to pin/unpin (admin only)
- [ ] Show pinned messages at top
- [ ] Limit to 3 pinned messages per group

**Estimated Time:** 5 hours

---

## ?? SECURITY ENHANCEMENTS

### 13. Authorization Checks
**Tasks:**
- [ ] Verify user is member before showing messages
- [ ] Verify admin rights for admin actions
- [ ] Prevent SQL injection (already done via EF Core)
- [ ] Rate limiting for create group API

**Estimated Time:** 4 hours

---

### 14. Audit Log
**Tasks:**
- [ ] Log group creation
- [ ] Log member add/remove
- [ ] Log admin transfers
- [ ] Log group deletion

**Estimated Time:** 3 hours

---

## ?? PERFORMANCE OPTIMIZATIONS

### 15. Caching
**Tasks:**
- [ ] Cache user list for GetAllUsers()
- [ ] Cache group member counts
- [ ] Invalidate cache on member changes

**Estimated Time:** 4 hours

---

### 16. Pagination
**Tasks:**
- [ ] Paginate message history
- [ ] Paginate member list (for large groups)
- [ ] Lazy load recent chats

**Estimated Time:** 5 hours

---

## ?? UI/UX IMPROVEMENTS

### 17. Better Modal Design
**Tasks:**
- [ ] Add animations for modal open/close
- [ ] Improve member selection UI
- [ ] Add avatar preview in member list
- [ ] Better error messages

**Estimated Time:** 3 hours

---

### 18. Mobile Responsive
**Tasks:**
- [ ] Test modal on mobile
- [ ] Adjust sizes for small screens
- [ ] Touch-friendly buttons
- [ ] Swipe gestures (optional)

**Estimated Time:** 4 hours

---

### 19. Dark Mode
**Tasks:**
- [ ] Add dark theme toggle
- [ ] Dark styles for modal
- [ ] Dark styles for group chat UI
- [ ] Save theme preference

**Estimated Time:** 6 hours

---

## ?? TESTING

### 20. Unit Tests
**Tasks:**
- [ ] Test CreateGroup() logic
- [ ] Test GetRecentChats() for groups
- [ ] Test member management
- [ ] Mock database context

**Estimated Time:** 8 hours

---

### 21. Integration Tests
**Tasks:**
- [ ] Test end-to-end group creation
- [ ] Test message sending in groups
- [ ] Test concurrent member operations

**Estimated Time:** 6 hours

---

## ?? DOCUMENTATION

### 22. API Documentation
**Tasks:**
- [ ] Document all group-related endpoints
- [ ] Add Swagger/OpenAPI support
- [ ] Create Postman collection

**Estimated Time:** 4 hours

---

### 23. User Guide
**Tasks:**
- [ ] Create user manual for group features
- [ ] Add screenshots
- [ ] Video tutorial (optional)

**Estimated Time:** 3 hours

---

## ?? TOTAL ESTIMATED TIME

| Priority | Tasks | Hours |
|----------|-------|-------|
| High | 3 | 12 |
| Medium | 5 | 21 |
| Low | 5 | 26 |
| Security | 2 | 7 |
| Performance | 2 | 9 |
| UI/UX | 3 | 13 |
| Testing | 2 | 14 |
| Documentation | 2 | 7 |
| **TOTAL** | **24** | **109 hours** |

---

## ?? NOTES

### Dependencies for Future Features
- **Avatar Upload:** May need package like `Microsoft.AspNetCore.StaticFiles`
- **Notifications:** Consider SignalR for real-time notifications
- **Caching:** Consider `Microsoft.Extensions.Caching.Memory`

### Database Considerations
- May need new tables: `Reactions`, `AuditLogs`
- May need indexes for better query performance

### Breaking Changes
None expected if following incremental approach

---

## ?? WORKFLOW

### For each feature:
1. Create feature branch from `master`
2. Implement changes
3. Write tests
4. Update documentation
5. Create pull request
6. Code review
7. Merge to `master`
8. Deploy to staging
9. Test in staging
10. Deploy to production

---

## ?? CONTACT

**Project Lead:** tutaki304  
**Repository:** https://github.com/tutaki304/ChatApp  
**Last Updated:** 2024-11-13

---

**END OF TODO LIST**
