const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || "https://localhost:7001/api"

interface ApiResponse<T> {
  data: T | null
  error: string | null
}

async function fetchApi<T>(endpoint: string, options?: RequestInit): Promise<ApiResponse<T>> {
  try {
    const token = typeof window !== "undefined" ? localStorage.getItem("token") : null
    const headers: HeadersInit = {
      "Content-Type": "application/json",
      ...(token && { Authorization: `Bearer ${token}` }),
      ...options?.headers,
    }

    const response = await fetch(`${API_BASE_URL}${endpoint}`, {
      ...options,
      headers,
    })

    const data = await response.json()

    if (!response.ok) {
      return { data: null, error: data.message || "An error occurred" }
    }

    return { data, error: null }
  } catch (error) {
    return { data: null, error: "Unable to connect to server" }
  }
}

// Products
export async function getProducts(params?: {
  categoryId?: number
  search?: string
  minPrice?: number
  maxPrice?: number
  sortBy?: string
  page?: number
  pageSize?: number
}) {
  const queryParams = new URLSearchParams()
  if (params?.categoryId) queryParams.append("categoryId", params.categoryId.toString())
  if (params?.search) queryParams.append("search", params.search)
  if (params?.minPrice) queryParams.append("minPrice", params.minPrice.toString())
  if (params?.maxPrice) queryParams.append("maxPrice", params.maxPrice.toString())
  if (params?.sortBy) queryParams.append("sortBy", params.sortBy)
  if (params?.page) queryParams.append("page", params.page.toString())
  if (params?.pageSize) queryParams.append("pageSize", params.pageSize.toString())

  return fetchApi<{
    products: Product[]
    totalCount: number
    page: number
    pageSize: number
    totalPages: number
  }>(`/products?${queryParams}`)
}

export async function getProduct(id: number) {
  return fetchApi<Product>(`/products/${id}`)
}

export async function getFeaturedProducts() {
  return fetchApi<Product[]>("/products/featured")
}

// Categories
export async function getCategories() {
  return fetchApi<Category[]>("/categories")
}

export async function getCategory(id: number) {
  return fetchApi<Category>(`/categories/${id}`)
}

// Orders
export async function createOrder(orderData: CreateOrderData) {
  return fetchApi<Order>("/orders", {
    method: "POST",
    body: JSON.stringify(orderData),
  })
}

export async function getOrders() {
  return fetchApi<Order[]>("/orders")
}

export async function getOrder(id: number) {
  return fetchApi<Order>(`/orders/${id}`)
}

// Types
export interface Product {
  id: number
  name: string
  description: string
  price: number
  originalPrice?: number
  stock: number
  imageUrl: string
  images: string[]
  categoryId: number
  categoryName: string
  rating: number
  reviewCount: number
  isFeatured: boolean
  createdAt: string
}

export interface Category {
  id: number
  name: string
  description: string
  imageUrl: string
  productCount: number
}

export interface Order {
  id: number
  orderNumber: string
  userId: number
  items: OrderItem[]
  subtotal: number
  tax: number
  shipping: number
  total: number
  status: string
  shippingAddress: Address
  billingAddress: Address
  paymentMethod: string
  createdAt: string
}

export interface OrderItem {
  id: number
  productId: number
  productName: string
  price: number
  quantity: number
  imageUrl: string
}

export interface Address {
  firstName: string
  lastName: string
  address1: string
  address2?: string
  city: string
  state: string
  zipCode: string
  country: string
  phone: string
}

export interface CreateOrderData {
  items: { productId: number; quantity: number }[]
  shippingAddress: Address
  billingAddress: Address
  paymentMethod: string
}
