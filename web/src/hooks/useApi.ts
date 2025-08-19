import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { api } from '../lib/api';
import { useAuth } from '../auth';

import type {
    UserResponse, CreateUserRequest,
    TimesheetResponse, TimesheetCardResponse, CreateTimesheetRequest, UpdateTimesheetRequest,
    LineItemResponse, CreateLineItemRequest, UpdateLineItemRequest
} from '../types';

// Users
export function useCreateUser() {
    return useMutation({
        mutationFn: (body: CreateUserRequest) => api<UserResponse>(`/api/users`, { json: body }),
    });
}

// Timesheets
export function useTimesheet(id: string, includeItems = true) {
    return useQuery({
        queryKey: ['timesheet', id, includeItems],
        queryFn: () => api<TimesheetResponse>(`/api/timesheets/${id}?includeItems=${includeItems}`),
        enabled: !!id,
    });
}

export function useUserTimesheets(userId: string) {
    return useQuery({
        queryKey: ['timesheets', userId],
        queryFn: () => api<TimesheetCardResponse[]>(`/api/timesheets?userId=${userId}`),
        enabled: !!userId,
    });
}

export function useCreateTimesheet() {
    const qc = useQueryClient();
    return useMutation({
        mutationFn: (body: CreateTimesheetRequest) => api<TimesheetResponse>(`/api/timesheets`, { json: body }),
        onSuccess: (ts) => {
            qc.invalidateQueries({ queryKey: ['timesheets', ts.userId] });
        }
    });
}


// Line items
export function useAddItem(timesheetId: string) {
    const qc = useQueryClient();
    return useMutation({
        mutationFn: (body: CreateLineItemRequest) => api<LineItemResponse>(`/api/timesheets/${timesheetId}/items`, { json: body }),
        onSuccess: () => {
            qc.invalidateQueries({ queryKey: ['timesheet', timesheetId, true] });
            qc.invalidateQueries({ queryKey: ['timesheets'] });
        }
    });
}

export function useUpdateItem(timesheetId: string, itemId: string) {
    const qc = useQueryClient();
    return useMutation({
        mutationFn: (body: UpdateLineItemRequest) => api<LineItemResponse>(`/api/timesheets/${timesheetId}/items/${itemId}`, { method: 'PUT', json: body }),
        onSuccess: () => {
            qc.invalidateQueries({ queryKey: ['timesheet', timesheetId, true] });
        }
    });
}

export function useDeleteItem(timesheetId: string) {
    const qc = useQueryClient();
    return useMutation({
        mutationFn: (itemId: string) => api<void>(`/api/timesheets/${timesheetId}/items/${itemId}`, { method: 'DELETE' }),
        onSuccess: () => {
            qc.invalidateQueries({ queryKey: ['timesheet', timesheetId, true] });
        }
    });
}

export function useMyTimesheets() {
    const { auth } = useAuth();
    return useQuery({
        queryKey: ['timesheets','my', auth.user?.id],
        queryFn: () => api<TimesheetCardResponse[]>(`/api/timesheets/my`),
        enabled: !!auth.token,
    });
}