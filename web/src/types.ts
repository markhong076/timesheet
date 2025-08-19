export type UserResponse = { id: string; email: string; fullName: string };
export type CreateUserRequest = { email: string; password: string; fullName: string };

export type LineItemResponse = { id: string; workDate: string; minutes: number; notes?: string | null };
export type CreateLineItemRequest = { workDate: string; minutes: number; notes?: string | null };
export type UpdateLineItemRequest = CreateLineItemRequest;

export type AuthResponse = {
    user: UserResponse;
    accessToken: string;
    expiresAt: string;
};
export type TimesheetResponse = {
    id: string;
    userId: string;
    description?: string | null;
    rate: number;
    totalTimeMinutes: number;
    totalCost: number;
    items?: LineItemResponse[] | null;
};
export type TimesheetCardResponse = {
    id: string;
    description?: string | null;
    rate: number;
    totalTimeMinutes: number;
    totalCost: number;
};
export type CreateTimesheetRequest = { 
    userId: string; 
    description?: string | null; 
    rate: number 
};
export type UpdateTimesheetRequest = { 
    description?: string | null; 
    rate: number 
};