"use client"

import { useState } from "react"
import useSWR from "swr"
import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import { Card, CardContent, CardHeader } from "@/components/ui/card"
import { Badge } from "@/components/ui/badge"
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table"
import { DropdownMenu, DropdownMenuContent, DropdownMenuItem, DropdownMenuTrigger } from "@/components/ui/dropdown-menu"
import { Skeleton } from "@/components/ui/skeleton"
import { Search, MoreHorizontal, Mail, UserX, UserCheck } from "lucide-react"
import { useToast } from "@/hooks/use-toast"

interface Customer {
  id: number
  firstName: string
  lastName: string
  email: string
  phone: string
  ordersCount: number
  totalSpent: number
  isActive: boolean
  createdAt: string
}

export default function AdminCustomersPage() {
  const [search, setSearch] = useState("")
  const { toast } = useToast()

  const { data, isLoading, mutate } = useSWR(["admin-customers", search], async () => {
    // Mock data for display
    return [
      {
        id: 2,
        firstName: "John",
        lastName: "Doe",
        email: "john.doe@email.com",
        phone: "+1-555-0101",
        ordersCount: 3,
        totalSpent: 2458.5,
        isActive: true,
        createdAt: "2023-06-15T10:00:00Z",
      },
      {
        id: 3,
        firstName: "Jane",
        lastName: "Smith",
        email: "jane.smith@email.com",
        phone: "+1-555-0102",
        ordersCount: 2,
        totalSpent: 1234.8,
        isActive: true,
        createdAt: "2023-07-22T14:30:00Z",
      },
      {
        id: 4,
        firstName: "Mike",
        lastName: "Johnson",
        email: "mike.johnson@email.com",
        phone: "+1-555-0103",
        ordersCount: 1,
        totalSpent: 970.92,
        isActive: true,
        createdAt: "2023-08-10T09:15:00Z",
      },
      {
        id: 5,
        firstName: "Sarah",
        lastName: "Williams",
        email: "sarah.williams@email.com",
        phone: "+1-555-0104",
        ordersCount: 4,
        totalSpent: 3892.4,
        isActive: true,
        createdAt: "2023-05-03T11:45:00Z",
      },
      {
        id: 6,
        firstName: "David",
        lastName: "Brown",
        email: "david.brown@email.com",
        phone: "+1-555-0105",
        ordersCount: 0,
        totalSpent: 0,
        isActive: false,
        createdAt: "2023-09-28T16:20:00Z",
      },
      {
        id: 7,
        firstName: "Emily",
        lastName: "Davis",
        email: "emily.davis@email.com",
        phone: "+1-555-0106",
        ordersCount: 2,
        totalSpent: 567.9,
        isActive: true,
        createdAt: "2023-10-14T13:00:00Z",
      },
      {
        id: 8,
        firstName: "Chris",
        lastName: "Wilson",
        email: "chris.wilson@email.com",
        phone: "+1-555-0107",
        ordersCount: 1,
        totalSpent: 299.0,
        isActive: true,
        createdAt: "2023-11-05T08:30:00Z",
      },
      {
        id: 9,
        firstName: "Lisa",
        lastName: "Anderson",
        email: "lisa.anderson@email.com",
        phone: "+1-555-0108",
        ordersCount: 3,
        totalSpent: 1845.6,
        isActive: true,
        createdAt: "2023-04-20T15:45:00Z",
      },
      {
        id: 10,
        firstName: "Robert",
        lastName: "Taylor",
        email: "robert.taylor@email.com",
        phone: "+1-555-0109",
        ordersCount: 2,
        totalSpent: 1123.4,
        isActive: true,
        createdAt: "2023-08-30T10:15:00Z",
      },
    ] as Customer[]
  })

  const customers = data || []

  const toggleCustomerStatus = async (customerId: number, currentStatus: boolean) => {
    try {
      toast({
        title: "Success",
        description: `Customer ${currentStatus ? "deactivated" : "activated"} successfully`,
      })
      mutate()
    } catch (error) {
      toast({ variant: "destructive", title: "Error", description: "Failed to update customer status" })
    }
  }

  return (
    <div className="p-8">
      <div className="mb-8">
        <h1 className="text-3xl font-bold">Customers</h1>
        <p className="text-muted-foreground">Manage your customer base</p>
      </div>

      <Card>
        <CardHeader>
          <div className="relative max-w-sm">
            <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
            <Input
              placeholder="Search customers..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              className="pl-10"
            />
          </div>
        </CardHeader>
        <CardContent>
          {isLoading ? (
            <div className="space-y-4">
              {Array.from({ length: 5 }).map((_, i) => (
                <Skeleton key={i} className="h-16 w-full" />
              ))}
            </div>
          ) : (
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Customer</TableHead>
                  <TableHead>Email</TableHead>
                  <TableHead>Phone</TableHead>
                  <TableHead>Orders</TableHead>
                  <TableHead>Total Spent</TableHead>
                  <TableHead>Status</TableHead>
                  <TableHead>Joined</TableHead>
                  <TableHead className="w-12"></TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {customers.map((customer) => (
                  <TableRow key={customer.id}>
                    <TableCell>
                      <div className="flex items-center gap-3">
                        <div className="h-10 w-10 rounded-full bg-primary/10 flex items-center justify-center">
                          <span className="text-sm font-medium text-primary">
                            {customer.firstName[0]}
                            {customer.lastName[0]}
                          </span>
                        </div>
                        <span className="font-medium">
                          {customer.firstName} {customer.lastName}
                        </span>
                      </div>
                    </TableCell>
                    <TableCell>{customer.email}</TableCell>
                    <TableCell>{customer.phone}</TableCell>
                    <TableCell>{customer.ordersCount}</TableCell>
                    <TableCell className="font-medium">${customer.totalSpent.toFixed(2)}</TableCell>
                    <TableCell>
                      <Badge variant={customer.isActive ? "secondary" : "destructive"}>
                        {customer.isActive ? "Active" : "Inactive"}
                      </Badge>
                    </TableCell>
                    <TableCell>{new Date(customer.createdAt).toLocaleDateString()}</TableCell>
                    <TableCell>
                      <DropdownMenu>
                        <DropdownMenuTrigger asChild>
                          <Button variant="ghost" size="icon">
                            <MoreHorizontal className="h-4 w-4" />
                          </Button>
                        </DropdownMenuTrigger>
                        <DropdownMenuContent align="end">
                          <DropdownMenuItem>
                            <Mail className="h-4 w-4 mr-2" />
                            Send Email
                          </DropdownMenuItem>
                          <DropdownMenuItem onClick={() => toggleCustomerStatus(customer.id, customer.isActive)}>
                            {customer.isActive ? (
                              <>
                                <UserX className="h-4 w-4 mr-2" />
                                Deactivate
                              </>
                            ) : (
                              <>
                                <UserCheck className="h-4 w-4 mr-2" />
                                Activate
                              </>
                            )}
                          </DropdownMenuItem>
                        </DropdownMenuContent>
                      </DropdownMenu>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          )}
        </CardContent>
      </Card>
    </div>
  )
}
