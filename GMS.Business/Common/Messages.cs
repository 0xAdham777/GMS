namespace GMS.Business.Common
{
    public static class Messages
    {
        // General
        public const string OperationSucceeded = "Operation completed successfully.";
        public const string OperationFailed = "Operation failed.";
        public const string ExceptionError = "An unexpected error occurred. Please try again later.";
        public const string InvalidOperation = "Invalid operation.";
        public const string DatabaseError = "A database error occurred.";
        public const string NotFound = "Record not found.";
        public const string AlreadyExists = "Record already exists.";
        public const string UpdateFailed = "Update failed. No changes were made.";
        public const string ValidatePassed = "Validation passed.";

        // Person
        public const string PersonDataRequired = "Person data is required.";
        public const string PersonNotFound = "Person not found.";
        public const string PersonAdded = "Person added successfully.";
        public const string PersonUpdated = "Person updated successfully.";
        public const string PersonDeleted = "Person deleted successfully.";
        public const string PersonAlreadyExists = "A person with this phone number already exists.";
        public const string PhoneNumberRequired = "Phone number is required.";
        public const string PhoneNumberAlreadyExists = "This phone number is already registered.";
        public const string EmailAlreadyExists = "This email is already registered.";
        public const string NationalIDAlreadyExists = "This national ID is already registered.";
        public const string FirstNameRequired = "First name is required.";
        public const string LastNameRequired = "Last name is required.";
        public const string InvalidGender = "Invalid gender value.";
        public const string PersonStillReferenced = "Cannot delete this person. It is still referenced by other records.";
        public const string InvalidPersonID = "Invalid person ID. It must be a positive integer.";

        // EmployeeRole
        public const string EmployeeRoleDataRequired = "Employee role data is required.";
        public const string EmployeeRoleNotFound = "Employee role not found.";
        public const string EmployeeRoleAdded = "Employee role added successfully.";
        public const string EmployeeRoleUpdated = "Employee role updated successfully.";
        public const string EmployeeRoleDeleted = "Employee role deleted successfully.";
        public const string EmployeeRoleNameRequired = "Role name is required.";
        public const string EmployeeRoleNameAlreadyExists = "An employee role with this name already exists.";
        public const string EmployeeRoleStillReferenced = "Cannot delete this employee role. It is still referenced by employees.";
        public const string InvalidEmployeeRoleID = "Invalid employee role ID. It must be a positive integer.";

        // Employee
        public const string EmployeeDataRequired = "Employee data is required.";
        public const string EmployeeNotFound = "Employee not found.";
        public const string EmployeeAdded = "Employee added successfully.";
        public const string EmployeeUpdated = "Employee updated successfully.";
        public const string EmployeeDeleted = "Employee deleted successfully.";
        public const string EmployeeAlreadyExists = "This person is already registered as an employee.";
        public const string EmployeeStillReferenced = "Cannot delete this employee. It is still referenced by other records.";
        public const string InvalidEmployeeID = "Invalid employee ID. It must be a positive integer.";

        // Member
        public const string MemberDataRequired = "Member data is required.";
        public const string MemberNotFound = "Member not found.";
        public const string MemberAdded = "Member added successfully.";
        public const string MemberUpdated = "Member updated successfully.";
        public const string MemberDeleted = "Member deleted successfully.";
        public const string MemberAlreadyExists = "This person is already registered as a member.";
        public const string MemberCodeAlreadyExists = "This member code already exists.";
        public const string RFIDTagAlreadyExists = "This RFID tag is already assigned to another member.";
        public const string MemberStillReferenced = "Cannot delete this member. It is still referenced by other records.";
        public const string InvalidMemberID = "Invalid member ID. It must be a positive integer.";
        public const string MemberAccountDeactivated = "Member account is deactivated.";
        public const string NoActiveSubscription = "No active subscription found.";
        public const string NoRemainingSessions = "No remaining sessions left.";

        // User
        public const string UserNotFound = "User not found.";
        public const string UserAdded = "User added successfully.";
        public const string UserUpdated = "User updated successfully.";
        public const string UserDeleted = "User deleted successfully.";
        public const string UsernameAlreadyExists = "This username is already taken.";
        public const string UserAlreadyExistsForEmployee = "An account already exists for this employee.";
        public const string InvalidCredentials = "Invalid username or password.";
        public const string UserStillReferenced = "Cannot delete this user. It is still referenced by other records.";
        public const string InvalidUserID = "Invalid user ID. It must be a positive integer.";
        public const string UserDataRequired = "User data is required.";
        public const string PasswordRequired = "Password is required.";

        // Role
        public const string RoleDataRequired = "Role data is required.";
        public const string RoleNotFound = "Role not found.";
        public const string RoleAdded = "Role added successfully.";
        public const string RoleUpdated = "Role updated successfully.";
        public const string RoleDeleted = "Role deleted successfully.";
        public const string RoleNameRequired = "Role name is required.";
        public const string RoleNameAlreadyExists = "A role with this name already exists.";
        public const string RoleStillReferenced = "Cannot delete this role. It is still referenced by users.";
        public const string InvalidRoleID = "Invalid role ID. It must be a positive integer.";

        // Permission
        public const string PermissionDataRequired = "Permission data is required.";
        public const string PermissionNotFound = "Permission not found.";
        public const string PermissionAdded = "Permission added successfully.";
        public const string PermissionUpdated = "Permission updated successfully.";
        public const string PermissionDeleted = "Permission deleted successfully.";
        public const string PermissionNameRequired = "Permission name is required.";
        public const string PermissionNameAlreadyExists = "A permission with this name already exists.";
        public const string PermissionStillReferenced = "Cannot delete this permission. It is still assigned to roles.";
        public const string InvalidPermissionID = "Invalid permission ID. It must be a positive integer.";

        // UserRole
        public const string UserRoleDataRequired = "User role data is required.";
        public const string UserRoleAdded = "Role assigned to user successfully.";
        public const string UserRoleUpdated = "User role updated successfully.";
        public const string UserRoleDeleted = "Role removed from user successfully.";
        public const string UserRoleAlreadyExists = "This role is already assigned to this user.";
        public const string UserRoleNotFound = "User-role assignment not found.";
        public const string InvalidUserRoleID = "Invalid user role ID. It must be a positive integer.";

        // RolePermission
        public const string RolePermissionDataRequired = "Role permission data is required.";
        public const string RolePermissionAdded = "Permission assigned to role successfully.";
        public const string RolePermissionUpdated = "Role permission updated successfully.";
        public const string RolePermissionDeleted = "Permission removed from role successfully.";
        public const string RolePermissionAlreadyExists = "This permission is already assigned to this role.";
        public const string RolePermissionNotFound = "Role-permission assignment not found.";
        public const string InvalidRolePermissionID = "Invalid role permission ID. It must be a positive integer.";

        // UserPermission
        public const string UserPermissionDataRequired = "User permission data is required.";
        public const string UserPermissionAdded = "Permission assigned to user successfully.";
        public const string UserPermissionUpdated = "User permission updated successfully.";
        public const string UserPermissionDeleted = "Permission removed from user successfully.";
        public const string UserPermissionAlreadyExists = "This permission is already directly assigned to this user.";
        public const string UserPermissionNotFound = "User-permission assignment not found.";
        public const string InvalidUserPermissionID = "Invalid user permission ID. It must be a positive integer.";

        // EmployeeSalary
        public const string EmployeeSalaryDataRequired = "Employee salary data is required.";
        public const string EmployeeSalaryNotFound = "Employee salary record not found.";
        public const string EmployeeSalaryAdded = "Employee salary added successfully.";
        public const string EmployeeSalaryUpdated = "Employee salary updated successfully.";
        public const string EmployeeSalaryDeleted = "Employee salary deleted successfully.";
        public const string EmployeeSalaryInvalidRange = "End date must be after start date.";
        public const string SalaryMustBePositive = "Salary must be greater than zero.";
        public const string InvalidEmployeeSalaryID = "Invalid employee salary ID. It must be a positive integer.";

        // SubscriptionPlan
        public const string SubscriptionPlanDataRequired = "Subscription plan data is required.";
        public const string SubscriptionPlanNotFound = "Subscription plan not found.";
        public const string SubscriptionPlanAdded = "Subscription plan added successfully.";
        public const string SubscriptionPlanUpdated = "Subscription plan updated successfully.";
        public const string SubscriptionPlanDeleted = "Subscription plan deleted successfully.";
        public const string PlanNameRequired = "Plan name is required.";
        public const string PlanDurationInvalid = "Duration must be greater than zero.";
        public const string PlanSessionsInvalid = "Number of sessions must be greater than zero and cannot exceed duration.";
        public const string PlanPriceInvalid = "Price cannot be negative.";
        public const string PlanNameAlreadyExists = "A subscription plan with this name already exists.";
        public const string SubscriptionPlanStillReferenced = "Cannot delete this subscription plan. It is still referenced by subscriptions.";
        public const string InvalidSubscriptionPlanID = "Invalid subscription plan ID. It must be a positive integer.";

        // Subscription
        public const string SubscriptionDataRequired = "Subscription data is required.";
        public const string SubscriptionNotFound = "Subscription not found.";
        public const string SubscriptionAdded = "Subscription added successfully.";
        public const string SubscriptionUpdated = "Subscription updated successfully.";
        public const string SubscriptionDateInvalid = "End date must be after start date.";
        public const string SubscriptionRemainingSessionsInvalid = "Remaining sessions cannot be negative.";
        public const string SubscriptionDeleted = "Subscription deleted successfully.";
        public const string SubscriptionStillReferenced = "Cannot delete this subscription.";
        public const string InvalidSubscriptionID = "Invalid subscription ID. It must be a positive integer.";

        // Attendance
        public const string AttendanceDataRequired = "Attendance data is required.";
        public const string AttendanceNotFound = "Attendance record not found.";
        public const string AttendanceAdded = "Attendance recorded successfully.";
        public const string AttendanceUpdated = "Attendance record updated successfully.";
        public const string AttendanceDeleted = "Attendance record deleted successfully.";
        public const string InvalidAttendanceMethod = "Invalid attendance method.";
        public const string InvalidAttendanceID = "Invalid attendance ID. It must be a positive integer.";

        // ProductCategory
        public const string ProductCategoryDataRequired = "Product category data is required.";
        public const string ProductCategoryNotFound = "Product category not found.";
        public const string ProductCategoryAdded = "Product category added successfully.";
        public const string ProductCategoryUpdated = "Product category updated successfully.";
        public const string ProductCategoryDeleted = "Product category deleted successfully.";
        public const string CategoryNameRequired = "Category name is required.";
        public const string CategoryNameAlreadyExists = "A category with this name already exists.";
        public const string ProductCategoryStillReferenced = "Cannot delete this category. It is still referenced by products.";
        public const string InvalidProductCategoryID = "Invalid product category ID. It must be a positive integer.";

        // Product
        public const string ProductDataRequired = "Product data is required.";
        public const string ProductNotFound = "Product not found.";
        public const string ProductAdded = "Product added successfully.";
        public const string ProductUpdated = "Product updated successfully.";
        public const string ProductDeleted = "Product deleted successfully.";
        public const string ProductNameRequired = "Product name is required.";
        public const string ProductNameAlreadyExists = "A product with this name already exists.";
        public const string ProductPriceInvalid = "Prices cannot be negative.";
        public const string ProductStillReferenced = "Cannot delete this product. It is still referenced by invoices.";
        public const string InvalidProductID = "Invalid product ID. It must be a positive integer.";

        // Invoice
        public const string InvoiceDataRequired = "Invoice data is required.";
        public const string InvoiceNotFound = "Invoice not found.";
        public const string InvoiceAdded = "Invoice created successfully.";
        public const string InvoiceUpdated = "Invoice updated successfully.";
        public const string InvoiceDeleted = "Invoice deleted successfully.";
        public const string InvoiceAmountInvalid = "Total amount cannot be negative.";
        public const string InvoiceDiscountInvalid = "Discount cannot be negative or exceed total amount.";
        public const string InvoiceStillReferenced = "Cannot delete this invoice. It has associated records.";
        public const string InvalidInvoiceID = "Invalid invoice ID. It must be a positive integer.";

        // InvoiceItem
        public const string InvoiceItemDataRequired = "Invoice item data is required.";
        public const string InvoiceItemNotFound = "Invoice item not found.";
        public const string InvoiceItemAdded = "Invoice item added successfully.";
        public const string InvoiceItemUpdated = "Invoice item updated successfully.";
        public const string InvoiceItemDeleted = "Invoice item deleted successfully.";
        public const string InvoiceItemQuantityInvalid = "Quantity must be greater than zero.";
        public const string InvalidInvoiceItemID = "Invalid invoice item ID. It must be a positive integer.";

        // InvoiceSubscription
        public const string InvoiceSubscriptionDataRequired = "Invoice subscription data is required.";
        public const string InvoiceSubscriptionNotFound = "Invoice subscription not found.";
        public const string InvoiceSubscriptionAdded = "Invoice subscription added successfully.";
        public const string InvoiceSubscriptionUpdated = "Invoice subscription updated successfully.";
        public const string InvoiceSubscriptionDeleted = "Invoice subscription deleted successfully.";
        public const string InvalidInvoiceSubscriptionID = "Invalid invoice subscription ID. It must be a positive integer.";

        // Payment
        public const string PaymentDataRequired = "Payment data is required.";
        public const string PaymentNotFound = "Payment not found.";
        public const string PaymentAdded = "Payment recorded successfully.";
        public const string PaymentUpdated = "Payment updated successfully.";
        public const string PaymentDeleted = "Payment deleted successfully.";
        public const string PaymentAmountInvalid = "Payment amount must be greater than zero.";
        public const string PaymentExceedsBalance = "Payment amount exceeds the remaining balance.";
        public const string InvalidPaymentID = "Invalid payment ID. It must be a positive integer.";

        // SpecializationType
        public const string SpecializationTypeDataRequired = "Specialization type data is required.";
        public const string SpecializationTypeNotFound = "Specialization type not found.";
        public const string SpecializationTypeAdded = "Specialization type added successfully.";
        public const string SpecializationTypeUpdated = "Specialization type updated successfully.";
        public const string SpecializationTypeDeleted = "Specialization type deleted successfully.";
        public const string SpecializationNameRequired = "Specialization name is required.";
        public const string SpecializationNameAlreadyExists = "A specialization with this name already exists.";
        public const string SpecializationTypeStillReferenced = "Cannot delete this specialization. It is still assigned to coaches.";
        public const string InvalidSpecializationTypeID = "Invalid specialization type ID. It must be a positive integer.";

        // Coach
        public const string CoachDataRequired = "Coach data is required.";
        public const string CoachNotFound = "Coach not found.";
        public const string CoachAdded = "Coach added successfully.";
        public const string CoachUpdated = "Coach updated successfully.";
        public const string CoachDeleted = "Coach deleted successfully.";
        public const string CoachAlreadyExists = "This employee already has a coach profile.";
        public const string CoachStillReferenced = "Cannot delete this coach. It is still referenced by training sessions.";
        public const string InvalidCoachID = "Invalid coach ID. It must be a positive integer.";

        // CoachSpecialization
        public const string CoachSpecializationDataRequired = "Coach specialization data is required.";
        public const string CoachSpecializationAdded = "Specialization assigned to coach successfully.";
        public const string CoachSpecializationUpdated = "Coach specialization updated successfully.";
        public const string CoachSpecializationDeleted = "Specialization removed from coach successfully.";
        public const string CoachSpecializationAlreadyExists = "This specialization is already assigned to this coach.";
        public const string CoachSpecializationNotFound = "Coach-specialization assignment not found.";
        public const string InvalidCoachSpecializationID = "Invalid coach specialization ID. It must be a positive integer.";

        // TrainingSession
        public const string TrainingSessionDataRequired = "Training session data is required.";
        public const string TrainingSessionNotFound = "Training session not found.";
        public const string TrainingSessionAdded = "Training session created successfully.";
        public const string TrainingSessionUpdated = "Training session updated successfully.";
        public const string TrainingSessionDeleted = "Training session deleted successfully.";
        public const string TrainingSessionTimeInvalid = "End time must be after start time.";
        public const string TrainingSessionCapacityInvalid = "Capacity must be greater than zero.";
        public const string TrainingSessionFull = "This training session is full.";
        public const string TrainingSessionStillReferenced = "Cannot delete this training session. It has registered members.";
        public const string InvalidTrainingSessionID = "Invalid training session ID. It must be a positive integer.";
        public const string SessionNameRequired = "Session name is required.";
        public const string InvalidSessionType = "Invalid session type.";

        // TrainingSessionMember
        public const string TrainingSessionMemberDataRequired = "Training session member data is required.";
        public const string TrainingSessionMemberNotFound = "Training session member record not found.";
        public const string TrainingSessionMemberAdded = "Member registered for training session successfully.";
        public const string TrainingSessionMemberUpdated = "Training session member status updated successfully.";
        public const string TrainingSessionMemberDeleted = "Member unregistered from training session successfully.";
        public const string TrainingSessionMemberAlreadyExists = "This member is already registered for this training session.";
        public const string InvalidTrainingSessionMemberID = "Invalid training session member ID. It must be a positive integer.";
        public const string InvalidSessionMemberStatus = "Invalid session member status.";

        // InventoryTransaction
        public const string InventoryTransactionDataRequired = "Inventory transaction data is required.";
        public const string InventoryTransactionNotFound = "Inventory transaction not found.";
        public const string InventoryTransactionAdded = "Inventory transaction recorded successfully.";
        public const string InventoryTransactionUpdated = "Inventory transaction updated successfully.";
        public const string InventoryTransactionDeleted = "Inventory transaction deleted successfully.";
        public const string InventoryTransactionQuantityInvalid = "Quantity must be greater than zero.";
        public const string InsufficientStock = "Insufficient stock for this operation.";
        public const string InvalidInventoryTransactionID = "Invalid inventory transaction ID. It must be a positive integer.";
        public const string InvalidTransactionType = "Invalid transaction type.";

        // AuditLog
        public const string AuditLogDataRequired = "Audit log data is required.";
        public const string AuditLogAdded = "Audit log recorded successfully.";
        public const string AuditLogUpdated = "Audit log updated successfully.";
        public const string AuditLogNotFound = "Audit log not found.";
        public const string InvalidAuditLogID = "Invalid audit log ID. It must be a positive integer.";
    }
}
